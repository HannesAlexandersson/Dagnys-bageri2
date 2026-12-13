using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;


namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<SupplierViewModel>();
        collection.AddTransient<SupplyViewModel>();
        collection.AddTransient<AddNewSupplyViewModel>();
        collection.AddTransient<AddNewSupplierViewModel>();
        collection.AddTransient<EditSupplierViewModel>();
        collection.AddTransient<EditSupplyViewModel>();

        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Supplier => c.GetRequiredService<SupplierViewModel>(),
            PageViewsEnum.Supply => c.GetRequiredService<SupplyViewModel>(),
            PageViewsEnum.AddSupply => c.GetRequiredService<AddNewSupplyViewModel>(),
            PageViewsEnum.AddSupplier => c.GetRequiredService<AddNewSupplierViewModel>(),
            PageViewsEnum.EditSupplier => c.GetRequiredService<EditSupplierViewModel>(),
            PageViewsEnum.EditSupply => c.GetRequiredService<EditSupplyViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
