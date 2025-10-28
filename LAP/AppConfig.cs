using System.Globalization;
using LAP.Models;
using Microsoft.Extensions.Configuration;
using WPFLocalizeExtension.Engine;

namespace LAP
{
    public static class AppConfig
    {
        private const string DefaultCultureCode = "ru-Ru";
        private const string SupportedLanguagesSection = "SupportedLanguages";
        private const string EnabledModulesSection = "EnabledModules";
        private const string SettingsShortName = "appsettings.json";
        private static readonly IConfigurationRoot Configuration;

        static AppConfig()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile(SettingsShortName, optional: true, reloadOnChange: true)
                .Build();

            InitializeCulture(Configuration["Culture"] ?? DefaultCultureCode);
        }

        public static string GetDefaultCulture()
        {
            return Configuration["DefaultLanguage"] ?? DefaultCultureCode;
        }

        public static IEnumerable<LanguageItem> GetSupportedLanguages()
        {
            var languages = new List<LanguageItem>();
            var section = Configuration.GetSection(SupportedLanguagesSection);

            foreach (var child in section.GetChildren())
            {
                var code = child.Value;
                if (string.IsNullOrEmpty(code))
                {
                    continue;
                }

                var culture = Thread.CurrentThread.CurrentUICulture;
                var resourceKey = $"LanguageName_{code}";
                var localizedObject = LocalizeDictionary.Instance.GetLocalizedObject(
                    "LAP.Resources",
                    "Dictionary",
                    resourceKey,
                    culture);

                var displayName = localizedObject.ToString();
                if (string.IsNullOrEmpty(displayName))
                {
                    displayName = code;
                }

                languages.Add(new LanguageItem { Code = code, DisplayName = displayName });
            }

            return languages;
        }

        public static IEnumerable<string> GetEnabledModules()
        {
            var modules = new List<string>();
            var section = Configuration.GetSection(EnabledModulesSection);

            foreach (var child in section.GetChildren())
            {
                var code = child.Value;
                if (!string.IsNullOrEmpty(code))
                {
                    modules.Add(code);
                }
            }

            return modules;
        }

        private static void InitializeCulture(string cultureCode)
        {
            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}
