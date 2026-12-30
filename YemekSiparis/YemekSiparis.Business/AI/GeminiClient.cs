using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using YemekSiparis.Domain.Exceptions;

namespace YemekSiparis.Business.AI
{
    public class GeminiClient
    {
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };

        private readonly string _apiKey;
        public string Model { get; }

        public GeminiClient(string apiKey, string model)
        {
            if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("API anahtarı boş olamaz.", nameof(apiKey));
            _apiKey = apiKey;
            Model = model;
        }

        public async Task<string> GenerateAsync(object govde)
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent")
            {
                Content = JsonContent.Create(govde)
            };
            istek.Headers.Add("x-goog-api-key", _apiKey);   

            try
            {
                using var yanit = await Http.SendAsync(istek);
                if (!yanit.IsSuccessStatusCode) throw new YapayZekaHatasiException(HataMesaji(yanit.StatusCode));

                using var doc = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync());
                var parcalar = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts");

                var sb = new StringBuilder();
                foreach (var parca in parcalar.EnumerateArray())
                    if (parca.TryGetProperty("text", out var metin)) sb.Append(metin.GetString());

                if (string.IsNullOrWhiteSpace(sb.ToString())) throw new YapayZekaHatasiException("Yapay zeka boş yanıt döndürdü.");
                return sb.ToString();
            }
            catch (YapayZekaHatasiException) { throw; }
            catch (TaskCanceledException ex) { throw new YapayZekaHatasiException("Yapay zeka zaman aşımına uğradı.", ex); }
            catch (HttpRequestException ex) { throw new YapayZekaHatasiException("Yapay zekaya ulaşılamadı (internet bağlantısını kontrol edin).", ex); }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
            {
                throw new YapayZekaHatasiException("Yapay zeka yanıtı anlaşılamadı.", ex);
            }
        }

        private static string HataMesaji(HttpStatusCode kod) => kod switch
        {
            HttpStatusCode.TooManyRequests => "Yapay zeka kullanım limiti doldu.",
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "API anahtarı geçersiz veya yetkisiz.",
            HttpStatusCode.BadRequest => "Yapay zeka isteği reddetti (model adı veya anahtar hatalı olabilir).",
            HttpStatusCode.NotFound => "Yapay zeka modeli bulunamadı (model adını kontrol edin).",
            _ => $"Yapay zeka servisi hata verdi ({(int)kod})."
        };
    }
}
