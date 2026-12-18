using Microsoft.Extensions.DependencyInjection;
using Takt.Services.Interfaces;

namespace Takt.Services.DependencyInjection;

public static class TaktServicesServiceCollectionExtensions
{
    public static IServiceCollection AddTaktServices(this IServiceCollection services)
    {
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktOperLogService, TaktOperLogService>();
        services.AddSingleton<TaktMesAccdbImportService>();
        services.AddSingleton<ITaktMesAccdbDownloadService, TaktMesAccdbDownloadService>();
        return services;
    }
}
