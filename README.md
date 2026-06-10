# CityExplorer – Nutikas Tallinna Giid

See on lihtsam õppeprojekt .NET MAUI jaoks.
Kood on tehtud nii, et junior developer saaks aru, mis toimub.

## Mis on projektis olemas

- MVVM arhitektuur
- Models: `Place`, `Category`
- ViewModels: `BaseViewModel`, `ExploreViewModel`, `FavoritesViewModel`, `SettingsViewModel`
- Views: `MainTabbedPage`, `ExplorePage`, `FavoritesPage`, `SettingsPage`
- SQLite lemmikute salvestamiseks
- CarouselView + IndicatorView
- CollectionView
- Emoji kategooriate menüü
- .resx tõlked: eesti, inglise, vene

## Kuidas töötab

### Explore

`ExplorePage.xaml` näitab UI-d.
`ExploreViewModel.cs` hoiab kohtade nimekirja ja filtreerib neid kategooria järgi.

Kui kasutaja vajutab kategooriat:

1. XAML kutsub `SelectCategoryCommand`.
2. ViewModel käivitab `SelectCategory` meetodi.
3. `Places` nimekiri tühjendatakse.
4. Valitud kategooria kohad lisatakse uuesti `Places` nimekirja.
5. CarouselView uueneb ise, sest `Places` on `ObservableCollection`.

### Favorites

`FavoritesViewModel.cs` loeb lemmikud SQLite andmebaasist.
Kustutamiseks kasutatakse `DeleteFavoriteCommand`.

### Settings

`SettingsViewModel.cs` sisaldab kolme lihtsat käsku:

- `SetEstonianCommand`
- `SetEnglishCommand`
- `SetRussianCommand`

Need kutsuvad `LocalizationService.SetLanguage(...)` meetodit.

## NuGet paketid

Projekt kasutab:

- sqlite-net-pcl
- SQLitePCLRaw.bundle_green

Kui vaja, saad käsitsi käivitada:

```bash
dotnet restore
```

## Käivitamine

1. Ava projekt Visual Studios.
2. Tee `Build -> Clean Solution`.
3. Tee `Build -> Rebuild Solution`.
4. Käivita Windows Machine või Android Emulator.

Kui pildifailide duplicate error tekib, jäta `Resources/Images` kausta ainult `.png` pildid ja eemalda sama nimega `.svg` failid.
