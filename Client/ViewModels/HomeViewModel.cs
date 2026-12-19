using System;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string WelcomeHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string WelcomeMsg1 { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string WelcomeMsg2 { get; set; } = string.Empty;
    public HomeViewModel()
    {
        PageTitle = "Dagnys Bageri ADMIN";
        WelcomeHeader = "Välkommen tillbaka"; // in the future when we have AUTH we can add personilzed welcome msg like for ex "Welcome Michael"
        WelcomeMsg1 = "Här hittar du alla leverantörer och råvaror bageriet har använt. Du kan söka, filtrera, ";
        WelcomeMsg2 = "lägga till och ta bort både råvarer och leverantörer. ";
    }
}
