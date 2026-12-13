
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
            // use the psotalcode repo to access the postalcodes table
            var postalCodes = await _postalCodeRepo!.ListAllAsync();
            // we need to know if the psotal code already exists in the table already or not
            var pCode = postalCodes.FirstOrDefault(p => p.Code == Supplier.PostalCode);
            if (pCode is null) // if it doesnt we create an new insert
            {
                pCode = new PostalCode
                {
                    Code = Supplier.PostalCode
                };

                _postalCodeRepo.Add(pCode);
            }
            var cities = await _cityRepo!.ListAllAsync(); // same reasoning with the cities

            var city = cities.FirstOrDefault(c =>
                c.Name.ToLower() == Supplier.City.Trim().ToLower());

            if (city is null)
            {// create a new if it doesnt already exists in the table
                city = new City
                {
                    Name = Supplier.City.Trim()
                };

                _cityRepo.Add(city);
            }
            supplier.Address.PostalCode = pCode;
            supplier.Address.PostalCode.City = city;
            await _supplierRepo.SaveAllAsync();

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
