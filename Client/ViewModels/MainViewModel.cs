using CommunityToolkit.Mvvm.ComponentModel;

namespace dagnys_bageri2.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}
