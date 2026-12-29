using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.UI
{
    public static class AppConfig
    {
        private static readonly IConfigurationRoot Config = new ConfigurationBuilder().AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true).AddEnvironmentVariables().Build();

        public static string? GeminiApiKey => Config["Gemini:ApiKey"];
        public static string GeminiModel => Config["Gemini:Model"] ?? "gemini-3.8-flash";
    }
}
