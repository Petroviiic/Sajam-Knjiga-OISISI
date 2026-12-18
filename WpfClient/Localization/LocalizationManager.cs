using System;
using System.ComponentModel;
using System.Globalization;
using WpfClient.Resources;

namespace WpfClient.Localization
{
    /// <summary> 
    /// Centralna klasa za lokalizaciju aplikacije. 
    /// Omogucava promenu jezika u runtime-u bez gasenja prozora:
    /// svaki XAML element koji je vezan (Binding) preko LocExtension-a
    /// se automatski osvezi kada se pozove SetLanguage. 
    /// </summary>
    public class LocalizationManager : INotifyPropertyChanged
    {
        private static readonly Lazy<LocalizationManager> _instance =
            new Lazy<LocalizationManager>(() => new LocalizationManager());

        public static LocalizationManager Instance => _instance.Value;

        public event PropertyChangedEventHandler? PropertyChanged; 

        private LocalizationManager()
        {
            // Podrazumevani jezik pri pokretanju aplikacije - srpski (neutralna resx datoteka)
            CurrentCulture = new CultureInfo("sr-Latn-RS");
        }

        private CultureInfo _currentCulture = CultureInfo.CurrentUICulture;
        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            private set => _currentCulture = value;
        }

        /// <summary>
        /// Indexer koji omogućava sintaksu {Binding [KljucIzResx]} u XAML-u.
        /// </summary>
        public string this[string key]
        {
            get
            {
                string? value = Strings.ResourceManager.GetString(key, _currentCulture);
                return value ?? $"#{key}#"; // ako ključ ne postoji, vidljivo je u UI-ju umesto da puca
            }
        }

        /// <summary>
        /// Menja trenutni jezik aplikacije i obaveštava SVE bind-ovane UI elemente
        /// da osveže svoje vrednosti (PropertyName = string.Empty znači "sve se promenilo").
        /// </summary>
        public void SetLanguage(CultureInfo culture)
        {
            CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }

        public void SetLanguage(string cultureCode)
        {
            SetLanguage(new CultureInfo(cultureCode));
        }


    }
}