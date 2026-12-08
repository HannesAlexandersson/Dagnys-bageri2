using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddNewSupplierViewModel : ViewModelBase
{
    public Array AddressTypeEnums => Enum.GetValues<AddressTypeEnum>(); // for the combobox alternatives


    private readonly IGenericRepository<Supplier>? _repo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private string _supplierId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;
    [ObservableProperty]
    public partial AddressCreateDto Address { get; set; } = new();


    public AddNewSupplierViewModel()
    {
        PageTitle = "Lägg till leverantör";
    }

    public AddNewSupplierViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        PageTitle = "Lägg till leverantör";
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
    }



    [RelayCommand]
    private async Task Delete(string id)
    {
        try
        {
            _supplierId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Cancel()
    {
        Console.WriteLine("Avbryter...");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private async Task Edit(int id)
    {
        var supplier = await _repo!.FindByIdAsync(id);
        if (supplier is not null)
        {
            Console.WriteLine(supplier.Name);
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
    }

    [RelayCommand]
    public void ShowPopUp()
    {
        _mainWindowViewModel!.IsBusy = true;
        ShowDialog = true;
    }

    [RelayCommand]
    private void Abort()
    {
        ShowDialog = false;

        _mainWindowViewModel!.IsBusy = false;
    }
}
