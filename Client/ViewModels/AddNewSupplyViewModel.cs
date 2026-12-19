using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class AddNewSupplyViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supply>? _supplyRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;

    [ObservableProperty]
    public partial SupplyCreateDto Supply { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<SupplierOptionDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string ValidationMessage { get; set; } = string.Empty;

    public AddNewSupplyViewModel()
    {
        PageTitle = "Lägg till råvara";
    }

    public AddNewSupplyViewModel(IGenericRepository<Supply> supplyRepo, IGenericRepository<Supplier> supplierRepo, MainWindowViewModel mainWindowViewModel)
    {
        _supplyRepo = supplyRepo;
        _supplierRepo = supplierRepo;
        _mainWindowViewModel = mainWindowViewModel;
        PageTitle = "Lägg till råvara";

        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        var suppliers = await _supplierRepo!.ListAsync(
            new SupplierSpecification(null, null));

        Suppliers = new ObservableCollection<SupplierOptionDto>(
            suppliers.Select(s => new SupplierOptionDto
            {
                Id = s.Id,
                Name = s.Name
            }));
    }

    [RelayCommand]
    private async Task Confirm()
    {
        if (Supply.PricePerKg <= 0)
        {
            ValidationMessage = "Du måste sätta priset per kilo till något mer än noll!";
            return;
        }
        if (Supply.SupplierId == null ||
         string.IsNullOrWhiteSpace(Supply.ArticleNumber) ||
         string.IsNullOrWhiteSpace(Supply.Name))
        {
            return;
        }

        try
        {
            var newSupply = new Supply
            {
                ArticleNumber = Supply.ArticleNumber,
                Name = Supply.Name,
                PricePerKg = Supply.PricePerKg,
                SupplierId = Supply.SupplierId.Value
            };

            _supplyRepo!.Add(newSupply);

            await _supplyRepo.SaveAllAsync();

            Supply = new SupplyCreateDto();

            ValidationMessage = string.Empty;
            _mainWindowViewModel!.GoToSuppliesCommand.Execute(null); // return to supplies view
        }
        catch (Exception ex)
        {
            ValidationMessage = "Ett fel uppstod när råvaran skulle sparas.";
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // turn off the loading indicator wether or not the operation was succesful           
            ShowDialog = false;
            _mainWindowViewModel!.IsBusy = false;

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