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
            // get all supplies from the db using the methods declared in the suppleir specification
            var entities = await _supplyRepo!.ListAsync(
             new SupplySpecification(null, null));
            // set the Supplies collection to the entitites which properties have been mapped using the DTO
            Supplies = new ObservableCollection<SupplyListDto>(
                entities.Select(c => c.MapTo()).ToList()
                );
            // get the specefic supply using the id
            var supply = entities.FirstOrDefault(c => c.Id == _supplyId);

            if (supply is not null) //if we find the supply with the id
            {

                _supplyRepo.Delete(supply); // we call the delete method with the supply object as argument
                await _supplyRepo!.SaveAllAsync(); // then save the collection 
                // then reload the list to render the updated list to the user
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
    { //cleanup states
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
        PopUpMessage = string.Empty;
    }

    [RelayCommand]
    private async Task Edit(int id)
    {
        ShowDialog = true;
        _mainWindowViewModel!.IsBusy = true;
        _mainWindowViewModel!.GoToEditSupplyCommand.Execute(id);// call the details view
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
