namespace CityExplore.Models;

// One category button in the emoji menu.
public class Category
{
    public string Key { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsSelected { get; set; }

    public string DisplayTitle
    {
        get
        {
            if (IsSelected)
                return Emoji + " " + Title + " ✓";

            return Emoji + " " + Title;
        }
    }
}
