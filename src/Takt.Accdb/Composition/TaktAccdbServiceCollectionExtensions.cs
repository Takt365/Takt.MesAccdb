// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Accdb.Composition
// 文件名称：TaktAccdbServiceCollectionExtensions.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：WinUI 层 MS.DI 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Accdb.Scheduling;
using Takt.Accdb.Services;
using Takt.Accdb.ViewModels;
using Takt.Accdb.Views;

namespace Takt.Accdb.Composition;

/// <summary>
/// WinUI 服务注册扩展。
/// </summary>
public static class TaktAccdbServiceCollectionExtensions
{
    /// <summary>
    /// 注册状态栏、调度、登录窗与各页 ViewModel、主窗。
    /// </summary>
    /// <param name="services">
    /// 服务集合。
    /// </param>
    /// <returns>
    /// 同一服务集合。
    /// </returns>
    public static IServiceCollection AddTaktAccdb(this IServiceCollection services)
    {
        services.AddSingleton<ITaktAppStatusService, TaktAppStatusService>();
        services.AddSingleton<ITaktDialogService, TaktDialogService>();
        services.AddSingleton<TaktUiDispatch>();
        services.AddSingleton<TaktDbConnectionViewModel>();
        services.AddSingleton<TaktHangfireScheduler>();
        services.AddSingleton<TaktAccdbDownloadJob>();
        services.AddSingleton<TaktBackupCompressJob>();
        services.AddTransient<TaktLoginViewModel>();
        services.AddTransient<TaktLoginWindow>();
        services.AddSingleton<TaktAccdbDownloadViewModel>();
        services.AddSingleton<TaktPermViewModel>();
        services.AddSingleton<TaktCultureManageViewModel>();
        services.AddSingleton<TaktTranslationManageViewModel>();
        services.AddSingleton<TaktSystemLogViewModel>();
        services.AddSingleton<TaktMainViewModel>();
        services.AddTransient<TaktMainWindow>();
        return services;
    }
}
