using System.Windows.Input;
using CityExplore.Services;

namespace CityExplore.ViewModels;

// ViewModel for the third tab: Settings.
// It changes the app language.
public class SettingsViewModel : BaseViewModel
{
    private readonly LocalizationService localizationService;

    public ICommand SetEstonianCommand { get; set; }
    public ICommand SetEnglishCommand { get; set; }
    public ICommand SetRussianCommand { get; set; }

    private string subtitle = string.Empty;
    public string Subtitle
    {
        get { return subtitle; }
        set
        {
            subtitle = value;
            OnPropertyChanged();
        }
    }

    private string languageText = string.Empty;
    public string LanguageText
    {
        get { return languageText; }
        set
        {
            languageText = value;
            OnPropertyChanged();
        }
    }

    private string selectLanguageText = string.Empty;
    public string SelectLanguageText
    {
        get { return selectLanguageText; }
        set
        {
            selectLanguageText = value;
            OnPropertyChanged();
        }
    }

    private string languageSavedText = string.Empty;
    public string LanguageSavedText
    {
        get { return languageSavedText; }
        set
        {
            languageSavedText = value;
            OnPropertyChanged();
        }
    }

    private string currentLanguageText = string.Empty;
    public string CurrentLanguageText
    {
        get { return currentLanguageText; }
        set
        {
            currentLanguageText = value;
            OnPropertyChanged();
        }
    }

    public SettingsViewModel(LocalizationService localizationService)
    {
        this.localizationService = localizationService;

        SetEstonianCommand = new Command(SetEstonianLanguage);
        SetEnglishCommand = new Command(SetEnglishLanguage);
        SetRussianCommand = new Command(SetRussianLanguage);

        localizationService.LanguageChanged += OnLanguageChanged;

        LoadTexts();
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        LoadTexts();
    }

    private void SetEstonianLanguage()
    {
        localizationService.SetLanguage("et");
    }

    private void SetEnglishLanguage()
    {
        localizationService.SetLanguage("en");
    }

    private void SetRussianLanguage()
    {
        localizationService.SetLanguage("ru");
    }

    private void LoadTexts()
    {
        Title = localizationService.GetText("SettingsTitle");
        Subtitle = localizationService.GetText("SettingsSubtitle");
        LanguageText = localizationService.GetText("Language");
        SelectLanguageText = localizationService.GetText("SelectLanguage");
        LanguageSavedText = localizationService.GetText("LanguageSaved");

        if (localizationService.CurrentLanguageCode == "ru")
            CurrentLanguageText = "Русский";
        else if (localizationService.CurrentLanguageCode == "en")
            CurrentLanguageText = "English";
        else
            CurrentLanguageText = "Eesti";
    }
}
