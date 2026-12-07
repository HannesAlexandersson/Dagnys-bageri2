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
using Microsoft.EntityFrameworkCore.Metadata;


namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private string _supplierId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;
    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public SupplierViewModel()
    {
        PageTitle = "Leverantörer";
    }
    public SupplierViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
        PageTitle = "Våra produkter";
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadProducts();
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

    private async void Init()
    {
        await LoadProducts();
    }

    private async Task LoadProducts()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new SupplierSpecification(SearchValue, null));
                Suppliers = new ObservableCollection<SupplierListDto>([.. entities.Select(p => p.MapTo())]);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}