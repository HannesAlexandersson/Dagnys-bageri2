using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.ViewModels;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Client;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();
        collection.AddLogging();
        // 1. create the dbcontext instance
        var builder = Host.CreateApplicationBuilder();
        // 2. use support for user secrets
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        // 3.fetch the connection string from user secrets
        var connectionString = builder.Configuration.GetConnectionString("pgsql");

        // 4. add the dbcontext as singleton
        collection.AddDbContext<DagnysDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        });

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();
        // get dbcontext with dependency injection
        var context = serviceProvider.GetRequiredService<DagnysDbContext>();
        //test connection to db TODO: remove when reachin production
        try
        {
            var canConnect = context.Database.CanConnect();

            Console.WriteLine($"Database connection: {canConnect}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database connection failed: {ex.Message}");
        }
        // run this when I have mockdata to seed the db TODO: Remove when going into production
        /*   try
          {
              context.Database.Migrate();
              SeedData.AddData(context);
          }
          catch (Exception ex)
          {
              Console.WriteLine(ex.Message);
              throw;
          } */


        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = vm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}