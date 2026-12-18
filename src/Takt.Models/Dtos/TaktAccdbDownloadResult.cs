namespace Takt.Models.Dtos;

/// <summary>
/// 一次 生产数据的汇总。
/// </summary>
public sealed class TaktAccdbDownloadResult
{
    public List<TaktAccdbFileResult> Files { get; } = [];

    public string Message { get; set; } = string.Empty;

    /// <summary>已有一次下载上传在执行，本次没有开始。</summary>
    public bool Skipped { get; set; }
}
