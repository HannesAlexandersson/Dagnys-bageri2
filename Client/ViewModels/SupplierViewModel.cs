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
    private int _supplierId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;
    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];
    [ObservableProperty]
    public partial string PopUpMessage { get; set; } = string.Empty;
    public SupplierViewModel()
    {
        PageTitle = "Leverantörer";
    }
    public SupplierViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
        PageTitle = "Leverantörer";
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            _supplierId = id;
            _mainWindowViewModel!.IsBusy = true;
            PopUpMessage = "Är du säker på att du vill ta bort leverantörern?";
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
        try
        {
            _mainWindowViewModel!.IsBusy = false;
            // get all suppliers from the db using the methods declared in the suppleir specification
            var entities = await _repo!.ListAsync(
                new SupplierSpecification(null, null));
            // set the Suppliers collection to the entitites which properties have been mapped using the DTO
            Suppliers = new ObservableCollection<SupplierListDto>(
                entities.Select(c => c.MapTo()).ToList()
            );
            // get the specefic supplier using the id
            var supplier = entities.FirstOrDefault(c => c.Id == _supplierId);
            // early return if we dont find a supplier with the id
            if (supplier is null)
            {
                return;
            }
            else // else we call the delete method with the supplier object as argument
            {
                _repo.Delete(supplier);
                //and save the updated collection
                await _repo!.SaveAllAsync();
                // and reload the collection to render a updated list
                await LoadSuppliers();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
            PopUpMessage = string.Empty;
        }

    }

    [RelayCommand]
    private void Cancel()
    {       //cleanup states
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
        PopUpMessage = string.Empty;
    }

    [RelayCommand]
    private void Edit(int id)
    {
        ShowDialog = true;
        _mainWindowViewModel!.IsBusy = true;
        _mainWindowViewModel!.GoToEditSupplierCommand.Execute(id); // call teh details view
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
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