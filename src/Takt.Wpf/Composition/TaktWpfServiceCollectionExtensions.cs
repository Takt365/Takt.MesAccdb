using Microsoft.Extensions.DependencyInjection;
using Takt.Wpf.Scheduling;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;
using Takt.Wpf.Views;

namespace Takt.Wpf.Composition;

public static class TaktWpfServiceCollectionExtensions
{
    public static IServiceCollection AddTaktWpf(this IServiceCollection services)
    {
        services.AddSingleton<ITaktAppStatusService, TaktAppStatusService>();
        services.AddSingleton<TaktUiDispatch>();
        services.AddSingleton<TaktHangfireScheduler>();
        services.AddSingleton<TaktAccdbDownloadJob>();
        services.AddSingleton<TaktBackupCompressJob>();
        services.AddTransient<TaktLoginViewModel>();
        services.AddTransient<TaktLoginWindow>();
        services.AddSingleton<TaktEcnDownloadViewModel>();
        services.AddSingleton<TaktMainViewModel>();
        services.AddTransient<TaktMainWindow>();
        return services;
    }
}
