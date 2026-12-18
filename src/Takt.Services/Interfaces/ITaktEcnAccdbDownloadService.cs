using Takt.Models.Dtos;

namespace Takt.Services.Interfaces;

/// <summary>
/// 生产数据：FTP 落到 DownFile，上传成功后再移到 BackFile。
/// </summary>
public interface ITaktMesAccdbDownloadService
{
    bool IsRunning { get; }

    TaktAccdbDownloadResult Download(CancellationToken cancellationToken = default);

    /// <summary>执行下载上传，并在每一步回调实时进度。</summary>
    TaktAccdbDownloadResult Download(Action<string>? progress, CancellationToken cancellationToken = default);

    /// <summary>定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。</summary>
    TaktBackupCompressResult CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>手工压缩：只压缩所选年月的散备份。</summary>
    TaktBackupCompressResult CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default);
}
