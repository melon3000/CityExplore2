using System.Collections.ObjectModel;
using System.Windows.Input;
using CityExplore.Models;
using CityExplore.Services;

namespace CityExplore.ViewModels;

// ViewModel for the first tab: Explore.
// It controls categories, carousel places and adding to favorites.
public class ExploreViewModel : BaseViewModel
{
    private readonly DatabaseService databaseService;
    private readonly LocalizationService localizationService;

    private readonly List<Place> allPlaces = new List<Place>();
    private string selectedCategoryKey = "History";

    public ObservableCollection<Place> Places { get; set; } = new ObservableCollection<Place>();
    public ObservableCollection<Category> Categories { get; set; } = new ObservableCollection<Category>();

    public ICommand SelectCategoryCommand { get; set; }
    public ICommand ShowPlaceCommand { get; set; }

    private string appTitle = "CityExplorer";
    public string AppTitle
    {
        get { return appTitle; }
        set
        {
            appTitle = value;
            OnPropertyChanged();
        }
    }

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

    private string cardHintText = string.Empty;
    public string CardHintText
    {
        get { return cardHintText; }
        set
        {
            cardHintText = value;
            OnPropertyChanged();
        }
    }

    public ExploreViewModel(DatabaseService databaseService, LocalizationService localizationService)
    {
        this.databaseService = databaseService;
        this.localizationService = localizationService;

        SelectCategoryCommand = new Command<Category>(SelectCategory);
        ShowPlaceCommand = new Command<Place>(async (place) => await ShowPlaceAsync(place));

        localizationService.LanguageChanged += OnLanguageChanged;

        LoadTexts();
        LoadCategories();
        LoadPlaces();
        ShowSelectedCategory();
    }

    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        LoadTexts();
        LoadCategories();
        LoadPlaces();
        ShowSelectedCategory();
    }

    private void LoadTexts()
    {
        Title = localizationService.GetText("ExploreTitle");
        AppTitle = localizationService.GetText("AppTitle");
        Subtitle = localizationService.GetText("ExploreSubtitle");
        CardHintText = localizationService.GetText("CardHint");
    }

    private void LoadCategories()
    {
        Categories.Clear();

        Categories.Add(MakeCategory("History", "🏰", localizationService.GetText("History")));
        Categories.Add(MakeCategory("Parks", "🌳", localizationService.GetText("Parks")));
        Categories.Add(MakeCategory("Food", "🍽️", localizationService.GetText("Food")));
        Categories.Add(MakeCategory("Culture", "🎨", localizationService.GetText("CultureCategory")));
        Categories.Add(MakeCategory("Sea", "🌊", localizationService.GetText("Sea")));
    }

    private Category MakeCategory(string key, string emoji, string title)
    {
        Category category = new Category();
        category.Key = key;
        category.Emoji = emoji;
        category.Title = title;
        category.IsSelected = key == selectedCategoryKey;
        return category;
    }

    private void SelectCategory(Category? category)
    {
        if (category == null)
            return;

        selectedCategoryKey = category.Key;

        LoadCategories();
        ShowSelectedCategory();
    }

    private void ShowSelectedCategory()
    {
        Places.Clear();

        foreach (Place place in allPlaces)
        {
            if (place.CategoryKey == selectedCategoryKey)
            {
                Places.Add(place);
            }
        }
    }

    private async Task ShowPlaceAsync(Place? place)
    {
        if (place == null)
            return;

        if (IsBusy)
            return;

        Page? page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page == null)
            return;

        IsBusy = true;

        bool addToFavorites = await page.DisplayAlert(
            place.Name,
            place.FullDescription,
            localizationService.GetText("AddToFavorites"),
            localizationService.GetText("Ok"));

        if (addToFavorites)
        {
            bool alreadyFavorite = await databaseService.IsFavoriteAsync(place.Name);

            if (alreadyFavorite)
            {
                await page.DisplayAlert(
                    localizationService.GetText("AlreadyFavorite"),
                    place.Name,
                    localizationService.GetText("Ok"));
            }
            else
            {
                bool added = await databaseService.AddFavoriteAsync(place);

                if (added)
                {
                    await page.DisplayAlert(
                        localizationService.GetText("AddedToFavorites"),
                        place.Name,
                        localizationService.GetText("Ok"));
                }
                else
                {
                    await page.DisplayAlert(
                        localizationService.GetText("Error"),
                        localizationService.GetText("ErrorMessage"),
                        localizationService.GetText("Ok"));
                }
            }
        }

        IsBusy = false;
    }

    private void LoadPlaces()
    {
        allPlaces.Clear();

        if (localizationService.CurrentLanguageCode == "ru")
            LoadRussianPlaces();
        else if (localizationService.CurrentLanguageCode == "en")
            LoadEnglishPlaces();
        else
            LoadEstonianPlaces();
    }

    private void AddPlace(string name, string shortText, string fullText, string image, string categoryKey, string emoji)
    {
        Place place = new Place();
        place.Name = name;
        place.ShortDescription = shortText;
        place.FullDescription = fullText;
        place.ImageName = image;
        place.CategoryKey = categoryKey;
        place.CategoryEmoji = emoji;
        place.CategoryTitle = GetCategoryTitle(categoryKey);

        allPlaces.Add(place);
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

    private void LoadEstonianPlaces()
    {
        AddPlace("Toompea loss", "Ajalooline loss ja Eesti parlamendi kodu.", "Toompea loss seisab Toompea mäel ja on üks Tallinna tähtsamaid ajaloolisi sümboleid. Tänapäeval töötab seal Riigikogu.", "toompea_castle.png", "History", "🏰");
        AddPlace("Aleksander Nevski katedraal", "Võimas õigeusu katedraal kuulsate kuplitega.", "Aleksander Nevski katedraal on rikkalikult kaunistatud kirik Toompeal. See on tuntud sibulkuplite, mosaiikide ja kellade poolest.", "alexander_nevsky.png", "History", "🏰");
        AddPlace("Raekoja plats", "Tallinna vanalinna keskaegne süda.", "Raekoja plats on olnud linna kohtumispaik sajandeid. Seda ümbritsevad värvikad majad, kohvikud ja gooti stiilis raekoda.", "town_hall_square.png", "History", "🏰");

        AddPlace("Kadrioru park", "Elegantne park lossi, aedade ja jalutusteedega.", "Kadrioru park on üks Tallinna ilusamaid rohelisi alasid. Siin on purskkaevud, muuseumid, lilleaiad ja rahulikud teed.", "kadriorg_park.png", "Parks", "🌳");
        AddPlace("Taani Kuninga aed", "Väike atmosfääriline aed linnamüüri kõrval.", "Taani Kuninga aed on rahulik ja legendidega seotud koht vanalinnas, kust avaneb ilus vaade keskaegsele Tallinnale.", "danish_kings_garden.png", "Parks", "🌳");

        AddPlace("Balti Jaama Turg", "Moodne turg toidu, disaini ja kohaliku eluga.", "Balti Jaama Turg ühendab tänavatoidu, värske kauba, kohvikud, vintage-poed ja kohaliku disaini.", "balti_jaama_turg.png", "Food", "🍽️");
        AddPlace("Telliskivi Loomelinnak", "Loomelinnak restoranide ja tänavakunstiga.", "Telliskivi Loomelinnak on elav piirkond, kus on restoranid, galeriid, disainipoed, üritused ja värvikas tänavakunst.", "telliskivi.png", "Food", "🍽️");

        AddPlace("KUMU kunstimuuseum", "Eesti juhtiv kunstimuuseum Kadriorus.", "KUMU tutvustab Eesti kunsti klassikast kaasaegsete töödeni. Ka hoone ise on tähelepanuväärne arhitektuuriline maamärk.", "kumu.png", "Culture", "🎨");
        AddPlace("Eesti Meremuuseum", "Merendusajalugu, laevad ja avastuslood.", "Eesti Meremuuseum räägib Tallinna tugevast sidemest merega läbi laevade, näituste ja põnevate lugude.", "maritime_museum.png", "Culture", "🎨");

        AddPlace("Pirita promenaad", "Värske mereõhk ja ilus jalutuskäik.", "Pirita promenaad sobib jalutamiseks, rattasõiduks ja merevaadete nautimiseks. Siit avaneb kaunis panoraam Tallinnale.", "pirita_promenade.png", "Sea", "🌊");
        AddPlace("Noblessner", "Moodne mereäärne kvartal kohvikute ja galeriidega.", "Noblessner on endine allveelaevatehas, millest on saanud kaasaegne piirkond restoranide, galerii, jahisadama ja tööstusarhitektuuriga.", "noblessner.png", "Sea", "🌊");
    }

    private void LoadEnglishPlaces()
    {
        AddPlace("Toompea Castle", "Historic castle and home of the Estonian Parliament.", "Toompea Castle stands on Toompea Hill and is one of Tallinn's most important historic landmarks. Today it houses the Riigikogu, the Parliament of Estonia.", "toompea_castle.png", "History", "🏰");
        AddPlace("Alexander Nevsky Cathedral", "A grand Orthodox cathedral with iconic domes.", "Alexander Nevsky Cathedral is a richly decorated Orthodox cathedral on Toompea Hill. It is famous for its onion domes, mosaics and impressive bells.", "alexander_nevsky.png", "History", "🏰");
        AddPlace("Town Hall Square", "The medieval heart of Tallinn Old Town.", "Town Hall Square has been Tallinn's social centre for centuries. It is surrounded by colourful merchant houses, cafés and the famous Gothic Town Hall.", "town_hall_square.png", "History", "🏰");

        AddPlace("Kadriorg Park", "Elegant park with palace gardens and quiet paths.", "Kadriorg Park remains one of Tallinn's most beautiful green spaces, with fountains, gardens, museums and peaceful walking paths.", "kadriorg_park.png", "Parks", "🌳");
        AddPlace("Danish King's Garden", "Small atmospheric garden near the city wall.", "Danish King's Garden is a quiet and legendary place in Tallinn Old Town. It offers medieval views, sculptures and a calm break from busy streets.", "danish_kings_garden.png", "Parks", "🌳");

        AddPlace("Balti Jaama Turg", "Modern market full of food, design and local life.", "Balti Jaama Turg combines street food, fresh produce, cafés, vintage shops and local design. It is a great place to taste modern Tallinn.", "balti_jaama_turg.png", "Food", "🍽️");
        AddPlace("Telliskivi Creative City", "Creative district with restaurants and street art.", "Telliskivi Creative City is a lively urban area with restaurants, design shops, galleries, events and colourful street art.", "telliskivi.png", "Food", "🍽️");

        AddPlace("KUMU Art Museum", "Estonia's leading art museum in Kadriorg.", "KUMU Art Museum presents Estonian art from classics to contemporary works. The building itself is a modern architectural landmark.", "kumu.png", "Culture", "🎨");
        AddPlace("Estonian Maritime Museum", "Sea history, ships and stories of exploration.", "The Estonian Maritime Museum introduces Tallinn's deep connection with the sea through historic ships, interactive exhibitions and maritime stories.", "maritime_museum.png", "Culture", "🎨");

        AddPlace("Pirita Promenade", "Fresh sea air and one of Tallinn's best walks.", "Pirita Promenade is perfect for walking, cycling and enjoying sea views. It connects the city with the beach and gives a beautiful panorama of Tallinn.", "pirita_promenade.png", "Sea", "🌊");
        AddPlace("Noblessner", "Trendy seaside quarter with cafés and galleries.", "Noblessner is a former submarine shipyard transformed into a modern seaside district with restaurants, galleries, a marina and industrial architecture.", "noblessner.png", "Sea", "🌊");
    }

    private void LoadRussianPlaces()
    {
        AddPlace("Замок Тоомпеа", "Исторический замок и дом парламента Эстонии.", "Замок Тоомпеа расположен на холме Тоомпеа и считается одним из главных исторических символов Таллинна. Сегодня здесь работает парламент Эстонии — Рийгикогу.", "toompea_castle.png", "History", "🏰");
        AddPlace("Собор Александра Невского", "Величественный православный собор с куполами.", "Собор Александра Невского — богато украшенный православный собор на Тоомпеа. Он известен куполами, мозаиками и мощным колокольным звоном.", "alexander_nevsky.png", "History", "🏰");
        AddPlace("Ратушная площадь", "Средневековое сердце Старого города.", "Ратушная площадь веками была центром городской жизни. Её окружают цветные купеческие дома, кафе и знаменитая готическая ратуша.", "town_hall_square.png", "History", "🏰");

        AddPlace("Парк Кадриорг", "Элегантный парк с дворцом и тихими аллеями.", "Парк Кадриорг — одно из самых красивых зелёных мест Таллинна. Здесь есть фонтаны, музеи, сады и спокойные дорожки для прогулок.", "kadriorg_park.png", "Parks", "🌳");
        AddPlace("Сад датского короля", "Небольшой атмосферный сад у городской стены.", "Сад датского короля — тихое легендарное место в Старом городе с красивыми видами на средневековый Таллинн.", "danish_kings_garden.png", "Parks", "🌳");

        AddPlace("Balti Jaama Turg", "Современный рынок с едой, дизайном и локальной жизнью.", "Balti Jaama Turg объединяет уличную еду, свежие продукты, кафе, винтажные магазины и местный дизайн.", "balti_jaama_turg.png", "Food", "🍽️");
        AddPlace("Telliskivi Creative City", "Креативный квартал с ресторанами и стрит-артом.", "Telliskivi Creative City — живой городской район с ресторанами, галереями, дизайн-магазинами, событиями и ярким стрит-артом.", "telliskivi.png", "Food", "🍽️");

        AddPlace("KUMU", "Главный художественный музей Эстонии в Кадриорге.", "KUMU показывает эстонское искусство от классики до современных работ. Само здание тоже является архитектурной достопримечательностью.", "kumu.png", "Culture", "🎨");
        AddPlace("Эстонский морской музей", "История моря, корабли и рассказы об открытиях.", "Эстонский морской музей рассказывает о связи Таллинна с морем через корабли, интерактивные выставки и морские истории.", "maritime_museum.png", "Culture", "🎨");

        AddPlace("Променад Пирита", "Морской воздух и одна из лучших прогулок в Таллинне.", "Променад Пирита отлично подходит для прогулок, велосипеда и морских видов. Отсюда открывается красивый вид на город.", "pirita_promenade.png", "Sea", "🌊");
        AddPlace("Noblessner", "Модный морской квартал с кафе и галереями.", "Noblessner — бывшая верфь подводных лодок, превращённая в современный морской район с ресторанами, галереями, мариной и индустриальной архитектурой.", "noblessner.png", "Sea", "🌊");
    }
}
