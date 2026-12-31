// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.DependencyInjection
// 文件名称：TaktServicesServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Services 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Services.Implementations.Auth;
using Takt.Services.Implementations.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Mapster;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Services.Validators;
using Takt.Models.Ports;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Services.DependencyInjection;

/// <summary>
/// 业务服务注册扩展。
/// </summary>
public static class TaktServicesServiceCollectionExtensions
{
    /// <summary>
    /// 注册本机信息、操作日志、种子、权限、多语言与 Access 导入下载等业务单例。
    /// </summary>
    /// <param name="services">
    /// 服务集合。
    /// </param>
    /// <returns>
    /// 同一 <paramref name="services"/>，便于链式调用。
    /// </returns>
    public static IServiceCollection AddTaktServices(this IServiceCollection services)
    {
        TypeAdapterConfig<TaktAccdbOperLog, TaktAccdbOperLogDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        TypeAdapterConfig<TaktAccdbOperLog, TaktAccdbOperLogExportDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        services.AddSingleton<ITaktAccdbRunLogService, TaktAccdbRunLogService>();
        services.AddSingleton<ITaktAccdbLoginLogService, TaktAccdbLoginLogService>();
        services.AddSingleton<ITaktLogMaintenanceService, TaktLogMaintenanceService>();
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktAccdbOperLogService, TaktAccdbOperLogService>();
        services.AddSingleton<ITaktSeedService, TaktSeedService>();
        services.AddSingleton<ITaktBizEntityValidator, TaktBizEntityValidator>();
        services.AddSingleton<ITaktRbacService, TaktRbacService>();
        services.AddSingleton<TaktAccdbMenuService>();
        services.AddSingleton<ITaktAccdbMenuService>(sp => sp.GetRequiredService<TaktAccdbMenuService>());
        services.AddSingleton<ITaktAccdbCultureService, TaktAccdbCultureService>();
        services.AddSingleton<ITaktAccdbTranslationService, TaktAccdbTranslationService>();
        services.AddSingleton<TaktMesAccdbImportService>();
        services.AddSingleton<ITaktMesAccdbDownloadService, TaktMesAccdbDownloadService>();
        services.AddSingleton<ITaktAccdbRoleMenuService, TaktAccdbRoleMenuService>();
        services.AddSingleton<ITaktAccdbRoleService, TaktAccdbRoleService>();
        services.AddSingleton<ITaktAccdbUserRoleService, TaktAccdbUserRoleService>();
        services.AddSingleton<ITaktAccdbUserService, TaktAccdbUserService>();
        services.AddSingleton<ITaktMesAccdbFileLogService, TaktMesAccdbFileLogService>();
        services.AddSingleton<ITaktPpSapEcnService, TaktPpSapEcnService>();
        services.AddSingleton<ITaktPpSapEcnSubService, TaktPpSapEcnSubService>();
        services.AddSingleton<ITaktPpSapManhourService, TaktPpSapManhourService>();
        services.AddSingleton<ITaktPpSapMaterialService, TaktPpSapMaterialService>();
        services.AddSingleton<ITaktPpSapModelDestService, TaktPpSapModelDestService>();
        services.AddSingleton<ITaktPpSapOrderSerialService, TaktPpSapOrderSerialService>();
        services.AddSingleton<ITaktPpSapOrdersService, TaktPpSapOrdersService>();
        return services;
    }
}
