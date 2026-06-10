using System.Globalization;
using System.Resources;

namespace CityExplore.Services;

// Simple localization service.
// It reads texts from .resx files and saves the selected language in Preferences.
public class LocalizationService
{
    private const string LanguageKey = "cityexplorer_language";

    private readonly ResourceManager resources =
        new ResourceManager("CityExplore.Resources.Strings.AppResources", typeof(LocalizationService).Assembly);

    public event EventHandler? LanguageChanged;

    public string CurrentLanguageCode { get; private set; } = "et";

    public void LoadSavedLanguage()
    {
        string savedLanguage = Preferences.Default.Get(LanguageKey, "et");
        SetLanguage(savedLanguage);
    }

    public void SetLanguage(string languageCode)
    {
        if (languageCode != "et" && languageCode != "en" && languageCode != "ru")
            languageCode = "et";

        CurrentLanguageCode = languageCode;

        CultureInfo culture = new CultureInfo(languageCode);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        Preferences.Default.Set(LanguageKey, languageCode);

        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public string GetText(string key)
    {
        string? text = resources.GetString(key, CultureInfo.CurrentUICulture);

        if (text == null)
            return key;

        return text;
    }
}
