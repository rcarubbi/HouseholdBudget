using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HouseholdBudget.Application;
using HouseholdBudget.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace HouseholdBudget.Desktop;

public partial class App : Avalonia.Application
{
    private ServiceProvider? services;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HouseholdBudget");
            Directory.CreateDirectory(directory);
            services = new ServiceCollection()
                .AddInfrastructure(Path.Combine(directory, "budget.db"))
                .AddApplication()
                .AddTransient<MainWindow>()
                .BuildServiceProvider();
            desktop.MainWindow = services.GetRequiredService<MainWindow>();
            desktop.Exit += (_, _) => services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
