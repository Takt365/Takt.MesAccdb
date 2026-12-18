namespace Takt.Models.Dtos;

/// <summary>
/// 单个 accdb 写入设变库的统计。
/// </summary>
public sealed class TaktAccdbImportOutcome
{
    public int RowCount { get; init; }

    public int Inserted { get; init; }

    public int Updated { get; init; }

    public string Target { get; init; } = string.Empty;

    /// <summary>导入已提交后的附加说明，例如设变通知邮件失败。</summary>
    public string Warning { get; init; } = string.Empty;
}
