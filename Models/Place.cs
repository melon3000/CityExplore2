using SQLite;

namespace CityExplore.Models;

// This class is both a normal C# object and a SQLite table.
public class Place
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string ImageName { get; set; } = string.Empty;
    public string CategoryKey { get; set; } = string.Empty;
    public string CategoryEmoji { get; set; } = string.Empty;
    public string CategoryTitle { get; set; } = string.Empty;

    // This property is not saved to SQLite. It is only for XAML display.
    [Ignore]
    public string CategoryDisplay
    {
        get { return CategoryEmoji + " " + CategoryTitle; }
    }
}
