using System.Threading.Tasks;
using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() { }

    public MainWindowViewModel(PageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Home);
    [RelayCommand]
    private void GoToSupplies() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Supply);
    [RelayCommand]
    private void GoToSuppliers() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Supplier);
    [RelayCommand]
    private void GoToAddSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddSupplier);
    [RelayCommand]
    private void GoToAddSupply() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddSupply);
    [RelayCommand]
    private async Task GoToEditSupplier(int supplierId)
    {
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.EditSupplier);
        await ((EditSupplierViewModel)CurrentView).Init(supplierId);
    }

    [RelayCommand]
    private async Task GoToEditSupply(int supplyId)
    {
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.EditSupply);
        await ((EditSupplyViewModel)CurrentView).Init(supplyId);
    }
}
