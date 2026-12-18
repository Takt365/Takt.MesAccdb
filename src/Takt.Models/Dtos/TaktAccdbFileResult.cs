namespace Takt.Models.Dtos;

/// <summary>
/// 单个 accdb 的下载、备份、上传结果。
/// </summary>
public sealed class TaktAccdbFileResult
{
    public string FileName { get; init; } = string.Empty;

    /// <summary>成功 / 跳过 / 失败。</summary>
    public string Status { get; init; } = string.Empty;

    public int RowCount { get; init; }

    public int Inserted { get; init; }

    public int Updated { get; init; }

    public string BackupPath { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string Summary
        => $"{Status}  {FileName}  行 {RowCount}  新增 {Inserted}  更新 {Updated}  {BackupPath}  {Message}";
}
