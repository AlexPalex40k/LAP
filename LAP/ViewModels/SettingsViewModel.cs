using LAP.Contracts.Interfaces;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using LAP.Models;
using LAP.Resources;
using WPFLocalizeExtension.Engine;

namespace LAP.ViewModels
{
    public class SettingsViewModel : IModuleViewModel, INotifyPropertyChanged
    {
        public SettingsViewModel()
        {
            DictionaryModuleHeader = "SettingsTab";
            ModuleIcon = "⚙";
            Title = "SettingsTabTitle";
            Description = "SettingsTabDescription";

            foreach (var languageItem in AppConfig.GetSupportedLanguages())
            {
                LanguageVms.Add(languageItem);
            }

            SelectedLanguage = LanguageVms.FirstOrDefault(lang => lang.Code == AppConfig.GetDefaultCulture()) ?? LanguageVms.First();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<LanguageItem> LanguageVms { get; } = new();

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        private LanguageItem _selectedLanguage;
        public LanguageItem SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;

                    OnPropertyChanged(nameof(SelectedLanguage));
                    ChangeLanguage(_selectedLanguage.Code);
                }
            }
        }

        protected void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private void ChangeLanguage(string languageCode)
        {
            var culture = new CultureInfo(languageCode);
            Thread.CurrentThread.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;

            Dictionary.Culture = culture;

            LocalizeDictionary.Instance.SetCurrentThreadCulture = true;
            LocalizeDictionary.Instance.Culture = culture;
        }
    }
}
