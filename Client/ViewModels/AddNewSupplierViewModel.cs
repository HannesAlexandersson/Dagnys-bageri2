using System;
using System.Collections.ObjectModel;
using System.Linq;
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

    private readonly IGenericRepository<AddressType>? _addressTypeRepo;
    private readonly IGenericRepository<PostalCode>? _postalCodeRepo;
    private readonly IGenericRepository<City>? _cityRepo;
    private readonly IGenericRepository<ContactPerson>? _contactPersonRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private string _supplierId = string.Empty;

    [ObservableProperty]
    public partial string ValidationMessage { get; set; } = string.Empty;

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

    public AddNewSupplierViewModel(IGenericRepository<Supplier> repo,
    IGenericRepository<AddressType> addressTypeRepo,
    IGenericRepository<PostalCode> postalCodeRepo,
    IGenericRepository<City> cityRepo,
    IGenericRepository<ContactPerson> contactPersonRepo,
    MainWindowViewModel mainWindowViewModel)
    {
        PageTitle = "Lägg till leverantör";
        _mainWindowViewModel = mainWindowViewModel;
        _repo = repo;
        _addressTypeRepo = addressTypeRepo;
        _postalCodeRepo = postalCodeRepo;
        _cityRepo = cityRepo;
        _contactPersonRepo = contactPersonRepo;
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
        ValidationMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(Phone) ||
            string.IsNullOrWhiteSpace(Email))
        {
            ValidationMessage = "Fyll i namn, telefon och email.";
            ShowDialog = false;
            _mainWindowViewModel!.IsBusy = false;
            return;
        }
        if (string.IsNullOrWhiteSpace(Address.AddressLine) ||
            string.IsNullOrWhiteSpace(Address.PostalCode) ||
            string.IsNullOrWhiteSpace(Address.City))
        {
            ValidationMessage = "Fyll i samtliga adressuppgifter.";
            ShowDialog = false;
            _mainWindowViewModel!.IsBusy = false;
            return;
        }
        try
        {
            // map the swedish enums to the english counterpart from the db
            var addressTypeName = Address.AddressType switch
            {
                AddressTypeEnum.Faktura => "Billing",
                AddressTypeEnum.Kontors => "Office",
                AddressTypeEnum.Leverans => "Shipping",
                _ => throw new ArgumentOutOfRangeException()
            };
            // find the selected address type
            var addressTypes = await _addressTypeRepo!.ListAllAsync();
            var addressType = addressTypes.FirstOrDefault(a =>
                a.Type == addressTypeName);
            if (addressType is null)
            {
                ValidationMessage = "Kunde inte hitta den valda adresstypen i databasen.";
                ShowDialog = false;
                return;
            }
            // check if city and postalcode exists, else create it!
            var cityName = Address.City.Trim();
            var postalCodeValue = Address.PostalCode.Trim();

            // load existing cities and postal codes
            var cities = await _cityRepo!.ListAllAsync();
            var postalCodes = await _postalCodeRepo!.ListAllAsync();

            // find the requested city
            var city = cities.FirstOrDefault(c =>
                c.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase));

            // find the requested postal code
            var postalCode = postalCodes.FirstOrDefault(p =>
                p.Code == postalCodeValue);

            // if the postal code exists, verify its city
            if (postalCode is not null)
            {
                if (city is null || postalCode.CityId != city.Id)
                {
                    ValidationMessage =
                        $"Postnumret {postalCodeValue} tillhör inte orten {cityName}.";

                    ShowDialog = false;
                    return;
                }
            }
            else
            {
                // create the city if it doesn't exist
                if (city is null)
                {
                    city = new City
                    {
                        Name = cityName
                    };

                    _cityRepo.Add(city);
                }

                //create the postal code
                postalCode = new PostalCode
                {
                    Code = postalCodeValue,
                    City = city
                };

                _postalCodeRepo.Add(postalCode);
            }

            ContactPerson? contactPerson = null;
            if (!string.IsNullOrWhiteSpace(ContactPerson))
            {
                contactPerson = new ContactPerson
                {
                    Name = ContactPerson.Trim()
                };

                _contactPersonRepo!.Add(contactPerson);
            }

            var address = new Address
            {
                AddressLine = Address.AddressLine.Trim(),
                AddressType = addressType,
                PostalCode = postalCode
            };

            var newSupplier = new Supplier
            {
                Name = Name.Trim(),
                Phone = Phone.Trim(),
                Email = Email.Trim(),
                ContactPerson = contactPerson,
                Address = address
            };
            _repo!.Add(newSupplier);
            var saved = await _repo.SaveAllAsync();
            if (saved)
            {
                ShowDialog = false;
                _mainWindowViewModel!.GoToSuppliersCommand.Execute(null);
            }
            else
            {
                ValidationMessage = "Leverantören kunde inte sparas.";
                ShowDialog = false;
            }
        }
        catch (Exception ex)
        {
            ValidationMessage = "Ett fel uppstod när leverantören skulle sparas.";
            ShowDialog = false;

            Console.WriteLine(ex);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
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

        ValidationMessage = "Edit funktionen är inte implementerad ännu!";
        ShowDialog = true;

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
