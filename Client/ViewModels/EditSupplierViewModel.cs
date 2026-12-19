
using System;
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

public partial class EditSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly IGenericRepository<PostalCode>? _postalCodeRepo;
    private readonly IGenericRepository<City>? _cityRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private int _supplierId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial SupplierListDto Supplier { get; set; } = null!;

    [ObservableProperty]
    public partial string PopUpMessage { get; set; } = string.Empty;

    public EditSupplierViewModel()
    {
    }

    public EditSupplierViewModel(
        IGenericRepository<Supplier> supplierRepo,
        IGenericRepository<City> cityRepo,
        IGenericRepository<PostalCode> postalCodeRepo,
        MainWindowViewModel mainWindowViewModel)
    {
        _cityRepo = cityRepo;
        _postalCodeRepo = postalCodeRepo;
        _supplierRepo = supplierRepo;
        _mainWindowViewModel = mainWindowViewModel;
    }

    [RelayCommand]
    private void Save()
    {
        PopUpMessage = "Vill du spara ändringarna?";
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
        await SaveChanges();
    }

    public async Task Init(int supplierId) // initilize the supplier with the Id
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            _supplierId = supplierId;

            var suppliers = await _supplierRepo!.ListAsync(
                new SupplierSpecification(id: supplierId));

            var supplier = suppliers.FirstOrDefault();

            if (supplier is null)
            {
                PopUpMessage = "Leverantören kunde inte hittas!";
                return;
            }

            PageTitle = supplier.Name;

            MapSupplier(supplier);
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

    private void MapSupplier(Supplier supplier)
    {
        Supplier = supplier.MapTo();
    }

    private async Task SaveChanges()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var suppliers = await _supplierRepo!.ListAsync(
                new SupplierSpecification(id: _supplierId));

            var supplier = suppliers.FirstOrDefault();

            if (supplier is null)
                return;

            // use the psotalcode repo to access the postalcodes table
            var postalCodeValue = Supplier.PostalCode.Trim();
            var cityName = Supplier.City.Trim();

            //fetch all existing postal codes and cities
            var postalCodes = await _postalCodeRepo!.ListAllAsync();
            var cities = await _cityRepo!.ListAllAsync();

            //fint the one that match
            var pCode = postalCodes.FirstOrDefault(p =>
                p.Code == postalCodeValue);

            // same for the citys
            var city = cities.FirstOrDefault(c =>
                c.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase));

            // if the postal code already exists in the db, we need to check its city
            if (pCode is not null)
            {
                if (city is null || pCode.CityId != city.Id)
                {
                    PopUpMessage = $"Postnumret {postalCodeValue} tillhör inte orten {cityName}. Var god se över så att du anger ett korrekt postnummer till orten!";
                    return;
                }
            }
            else
            {
                //create a city if it doesn't exist
                if (city is null)
                {
                    city = new City
                    {
                        Name = cityName
                    };

                    _cityRepo.Add(city);
                }

                //make a new 
                pCode = new PostalCode
                {
                    Code = postalCodeValue,
                    City = city
                };

                _postalCodeRepo.Add(pCode);
            }
            //ONLY if the postalcodes adn city update worked we go on and modify the rest of the data
            // update thesupplier information
            supplier.Name = Supplier.Name;
            supplier.Phone = Supplier.Phone;
            supplier.Email = Supplier.Email;

            // then check if the contactperson data exist
            if (string.IsNullOrWhiteSpace(Supplier.ContactPerson) ||
                Supplier.ContactPerson == "Saknas")
            {
                supplier.ContactPerson = null;
                supplier.ContactPersonId = null;
            }//or is null
            else if (supplier.ContactPerson is null)
            {
                supplier.ContactPerson = new ContactPerson
                {
                    Name = Supplier.ContactPerson
                };
            }// and change it or add it 
            else
            {
                supplier.ContactPerson.Name = Supplier.ContactPerson;
            }

            // update the suppliers existing address
            supplier.Address.AddressLine = Supplier.Address;
            // update the postalcode
            supplier.Address.PostalCode = pCode;
            // sav it all
            await _supplierRepo.SaveAllAsync();

            ShowDialog = false;
            _mainWindowViewModel.GoToSuppliersCommand.Execute(null);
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
