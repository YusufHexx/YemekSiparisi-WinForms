using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Data.Storage
{

    public class ImageStorage : IImageStorage
    {
        private const long MaxBoyut = 5 * 1024 * 1024;
        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png" };

        public static string Klasor
        {
            get
            {
                var yol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YemekSiparis", "Images"); Directory.CreateDirectory(yol);
                return yol;
            }
        }

        public string Kaydet(string kaynakDosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(kaynakDosyaYolu) || !File.Exists(kaynakDosyaYolu))
                throw new DogrulamaHatasiException("Seçilen fotoğraf dosyası bulunamadı.");

            var uzanti = Path.GetExtension(kaynakDosyaYolu).ToLowerInvariant();
            if (!Uzantilar.Contains(uzanti))
                throw new DogrulamaHatasiException("Yalnızca JPG ve PNG fotoğraflar yüklenebilir.");
            if (new FileInfo(kaynakDosyaYolu).Length > MaxBoyut)
                throw new DogrulamaHatasiException("Fotoğraf en fazla 5 MB olabilir.");
            if (!GecerliBaslik(kaynakDosyaYolu, uzanti))
                throw new DogrulamaHatasiException("Dosya geçerli bir JPG/PNG görüntüsü değil.");

            var ad = Guid.NewGuid().ToString("N") + (uzanti == ".png" ? ".png" : ".jpg");
            try
            {
                File.Copy(kaynakDosyaYolu, Path.Combine(Klasor, ad));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new DogrulamaHatasiException("Fotoğraf kaydedilemedi: " + ex.Message);
            }
            return ad;
        }

        public string? TamYol(string? dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return null;
            var yol = Path.Combine(Klasor, Path.GetFileName(dosyaAdi));   
            return File.Exists(yol) ? yol : null;
        }

        public void Sil(string? dosyaAdi)
        {
            var yol = TamYol(dosyaAdi);
            if (yol == null) return;
            try { File.Delete(yol); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        private static bool GecerliBaslik(string yol, string uzanti)
        {
            Span<byte> b = stackalloc byte[8];
            using var fs = File.OpenRead(yol);
            if (fs.Read(b) < 8) return false;
            return uzanti == ".png"
                ? b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47
                : b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF;
        }
    }
}
