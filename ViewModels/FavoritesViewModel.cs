using System.Collections.ObjectModel;
using System.Windows.Input;
using CityExplore.Models;
using CityExplore.Services;

namespace CityExplore.ViewModels;

// ViewModel for the second tab: Favorites.
// It loads saved places from SQLite and deletes them.
public class FavoritesViewModel : BaseViewModel
{
    private readonly DatabaseService databaseService;
    private readonly LocalizationService localizationService;

    public ObservableCollection<Place> Favorites { get; set; } = new ObservableCollection<Place>();

    public ICommand LoadFavoritesCommand { get; set; }
    public ICommand DeleteFavoriteCommand { get; set; }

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

    private string noFavoritesText = string.Empty;
    public string NoFavoritesText
    {
        get { return noFavoritesText; }
        set
        {
            noFavoritesText = value;
            OnPropertyChanged();
        }
    }

    private string noFavoritesHint = string.Empty;
    public string NoFavoritesHint
    {
        get { return noFavoritesHint; }
        set
        {
            noFavoritesHint = value;
            OnPropertyChanged();
        }
    }

    private string removeText = string.Empty;
    public string RemoveText
    {
        get { return removeText; }
        set
        {
            removeText = value;
            OnPropertyChanged();
        }
    }

    public FavoritesViewModel(DatabaseService databaseService, LocalizationService localizationService)
    {
        this.databaseService = databaseService;
        this.localizationService = localizationService;

        LoadFavoritesCommand = new Command(async () => await LoadFavoritesAsync());
        DeleteFavoriteCommand = new Command<Place>(async (place) => await DeleteFavoriteAsync(place));

        localizationService.LanguageChanged += OnLanguageChanged;

        LoadTexts();
    }

    private async void OnLanguageChanged(object? sender, EventArgs e)
    {
        LoadTexts();
        await LoadFavoritesAsync();
    }

    private void LoadTexts()
    {
        Title = localizationService.GetText("FavoritesTitle");
        Subtitle = localizationService.GetText("FavoritesSubtitle");
        NoFavoritesText = localizationService.GetText("NoFavorites");
        NoFavoritesHint = localizationService.GetText("NoFavoritesHint");
        RemoveText = localizationService.GetText("Remove");
    }

    public async Task LoadFavoritesAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        List<Place> savedPlaces = await databaseService.GetFavoritesAsync();

        Favorites.Clear();

        foreach (Place place in savedPlaces)
        {
            place.CategoryTitle = GetCategoryTitle(place.CategoryKey);
            Favorites.Add(place);
        }

        IsBusy = false;
    }

    private async Task DeleteFavoriteAsync(Place? place)
    {
        if (place == null)
            return;

        await databaseService.DeleteFavoriteAsync(place);
        await LoadFavoritesAsync();
    }

    private string GetCategoryTitle(string categoryKey)
    {
        if (categoryKey == "History") return localizationService.GetText("History");
        if (categoryKey == "Parks") return localizationService.GetText("Parks");
        if (categoryKey == "Food") return localizationService.GetText("Food");
        if (categoryKey == "Culture") return localizationService.GetText("CultureCategory");
        if (categoryKey == "Sea") return localizationService.GetText("Sea");

        return categoryKey;
    }
}
