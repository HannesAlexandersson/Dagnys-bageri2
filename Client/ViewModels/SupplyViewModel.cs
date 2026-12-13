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

public partial class SupplyViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supply>? _supplyRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;

    private int _supplyId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }
    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<SupplyListDto> Supplies { get; set; } = [];

    [ObservableProperty]
    public partial string PopUpMessage { get; set; } = string.Empty;


    public SupplyViewModel()
    {
        PageTitle = "Råvaru vy";
    }

    public SupplyViewModel(IGenericRepository<Supply> repo, MainWindowViewModel mainWindowViewModel)
    {
        PageTitle = "Råvaru vy";
        _supplyRepo = repo;
        _mainWindowViewModel = mainWindowViewModel;
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadSupplies();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            _supplyId = id;
            _mainWindowViewModel!.IsBusy = true;
            PopUpMessage = "Är du säker på att du vill ta bort råvaran?";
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
            _mainWindowViewModel!.IsBusy = true;

            var entities = await _supplyRepo!.ListAsync(
             new SupplySpecification(null, null));

            Supplies = new ObservableCollection<SupplyListDto>(
                entities.Select(c => c.MapTo()).ToList()
                );

            var supply = entities.FirstOrDefault(c => c.Id == _supplyId);

            if (supply is not null)
            {

                _supplyRepo.Delete(supply);
                await _supplyRepo!.SaveAllAsync();

                await LoadSupplies();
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
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
        PopUpMessage = string.Empty;
    }

    [RelayCommand]
    private async Task Edit()
    {
        ShowDialog = true;
        _mainWindowViewModel!.IsBusy = true;
        PopUpMessage = "Edit funktionalitteten är inte implementerad ännu!";
    }

    private async void Init()
    {
        await LoadSupplies();
    }

    private async Task LoadSupplies()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_supplyRepo is not null)
            {
                var entities = await _supplyRepo.ListAsync(new SupplySpecification(SearchValue, null));
                Supplies = new ObservableCollection<SupplyListDto>([.. entities.Select(s => s.MapTo())]);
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
