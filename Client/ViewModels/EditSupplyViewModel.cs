
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class EditSupplyViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supply>? _supplyRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;

    private int _supplyId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial SupplyListDto Supply { get; set; } = null!;

    [ObservableProperty]
    public partial ObservableCollection<SupplierOptionDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial SupplierOptionDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string PopUpMessage { get; set; } = string.Empty;

    public EditSupplyViewModel()
    {
    }

    public EditSupplyViewModel(
        IGenericRepository<Supply> supplyRepo,
        IGenericRepository<Supplier> supplierRepo,
        MainWindowViewModel mainWindowViewModel)
    {
        _supplyRepo = supplyRepo;
        _supplierRepo = supplierRepo;
        _mainWindowViewModel = mainWindowViewModel;
    }

    [RelayCommand]
    private void Save()
    {
        ShowDialog = true;
    }

    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        await SaveChanges();
    }

    public async Task Init(int supplyId)
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            _supplyId = supplyId;

            var supplies = await _supplyRepo!.ListAsync(
                new SupplySpecification(null, null, id: supplyId));

            var supply = supplies.FirstOrDefault();

            if (supply is null)
            {
                PopUpMessage = "Råvaran kunde inte hittas!";
                return;
            }

            PageTitle = supply.Name;

            // Load the available suppliers for the ComboBox
            var supplierEntities = await _supplierRepo!.ListAllAsync();

            Suppliers = new ObservableCollection<SupplierOptionDto>(
                supplierEntities.Select(s => new SupplierOptionDto
                {
                    Id = s.Id,
                    Name = s.Name
                }));

            // Select the supplier currently assigned to this supply
            SelectedSupplier = Suppliers.FirstOrDefault(
                s => s.Id == supply.SupplierId);

            // Map the entity to the DTO used by the form
            Supply = supply.MapTo();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }

    private async Task SaveChanges()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var supplies = await _supplyRepo!.ListAsync(
                new SupplySpecification(null, null, id: _supplyId));

            var supply = supplies.FirstOrDefault();

            if (supply is null)
            {
                PopUpMessage = "Råvaran kunde inte hittas!";
                return;
            }

            //supply information
            supply.ArticleNumber = Supply.ArticleNumber;
            supply.Name = Supply.Name;
            supply.PricePerKg = Supply.PricePerKg;

            // supplier relationship
            supply.SupplierId = SelectedSupplier?.Id;

            await _supplyRepo.SaveAllAsync();

            _mainWindowViewModel!.GoToSuppliesCommand.Execute(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}
