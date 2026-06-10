using CityExplore.Services;

namespace CityExplore.Views;

public partial class MainTabbedPage : TabbedPage
{
    private readonly LocalizationService localizationService;

    public MainTabbedPage(
        ExplorePage explorePage,
        FavoritesPage favoritesPage,
        SettingsPage settingsPage,
        LocalizationService localizationService)
    {
        InitializeComponent();

        this.localizationService = localizationService;

        Children.Add(explorePage);
        Children.Add(favoritesPage);
        Children.Add(settingsPage);

        localizationService.LanguageChanged += OnLanguageChanged;
        UpdateTitles();
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        UpdateTitles();
    }

    private void UpdateTitles()
    {
        if (Children.Count < 3)
            return;

        Children[0].Title = localizationService.GetText("ExploreTitle");
        Children[1].Title = localizationService.GetText("FavoritesTitle");
        Children[2].Title = localizationService.GetText("SettingsTitle");
    }
}
