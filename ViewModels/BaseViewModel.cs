using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CityExplore.ViewModels;

// BaseViewModel is a small helper class for MVVM.
// It tells XAML when a property value has changed.
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool isBusy;
    public bool IsBusy
    {
        get { return isBusy; }
        set
        {
            isBusy = value;
            OnPropertyChanged();
        }
    }

    private string title = string.Empty;
    public string Title
    {
        get { return title; }
        set
        {
            title = value;
            OnPropertyChanged();
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
