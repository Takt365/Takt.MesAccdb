// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktMesAccdbDownloadService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：生产数据：FTP 落到 DownFile，上传成功后再移到 BackFile。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 生产数据：FTP 落到 DownFile，上传成功后再移到 BackFile。
/// </summary>
public interface ITaktMesAccdbDownloadService
{
    /// <summary>
    /// 是否正在执行。
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 执行下载上传。
    /// </summary>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 下载结果。
    /// </returns>
    TaktAccdbDownloadDto Download(CancellationToken cancellationToken = default);

    /// <summary>
    /// 执行下载上传，并在每一步回调实时进度。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 下载结果。
    /// </returns>
    TaktAccdbDownloadDto Download(Action<string>? progress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    TaktBackupCompressDto CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 手工压缩：只压缩所选年月的散备份。
    /// </summary>
    /// <param name="year">
    /// 年。
    /// </param>
    /// <param name="month">
    /// 月。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    TaktBackupCompressDto CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default);
}
