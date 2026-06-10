using CityExplore.Models;
using SQLite;

namespace CityExplore.Services;

// Simple SQLite service for favorites.
// It creates the database, reads favorites, adds favorites and deletes favorites.
public class DatabaseService
{
    private SQLiteAsyncConnection? database;

    private async Task CreateDatabaseAsync()
    {
        if (database != null)
            return;

        SQLitePCL.Batteries_V2.Init();

        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "cityexplorer.db3");
        database = new SQLiteAsyncConnection(databasePath);

        await database.CreateTableAsync<Place>();
    }

    public async Task<List<Place>> GetFavoritesAsync()
    {
        try
        {
            await CreateDatabaseAsync();
            return await database!.Table<Place>().ToListAsync();
        }
        catch
        {
            return new List<Place>();
        }
    }

    public async Task<bool> IsFavoriteAsync(string name)
    {
        try
        {
            await CreateDatabaseAsync();

            Place? place = await database!.Table<Place>()
                .Where(p => p.Name == name)
                .FirstOrDefaultAsync();

            return place != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> AddFavoriteAsync(Place place)
    {
        try
        {
            await CreateDatabaseAsync();

            bool alreadyExists = await IsFavoriteAsync(place.Name);
            if (alreadyExists)
                return false;

            // We create a new object so SQLite can give it a new Id.
            Place favorite = new Place
            {
                Name = place.Name,
                ShortDescription = place.ShortDescription,
                FullDescription = place.FullDescription,
                ImageName = place.ImageName,
                CategoryKey = place.CategoryKey,
                CategoryEmoji = place.CategoryEmoji,
                CategoryTitle = place.CategoryTitle
            };

            await database!.InsertAsync(favorite);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task DeleteFavoriteAsync(Place place)
    {
        try
        {
            await CreateDatabaseAsync();
            await database!.DeleteAsync(place);
        }
        catch
        {
            // In a student project we do not crash the app if delete fails.
        }
    }
}
