using System.Data;
using System.Globalization;
using SqlSugar;
using Takt.Infrastructure.Db;
using Takt.Infrastructure.Mail;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Models.Options;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 将 accdb 写入既有 Sap_Data 表。不建表、不改表。
/// ec.accdb / ec_sub.accdb 仍按设变号写入 PP_SapEcn / PP_SapEcnSub。
/// order / serial / st / item / model 写入工单、序列号、工时、物料、机种仕向。
/// </summary>
public sealed partial class TaktMesAccdbImportService
{
    private static readonly int[] HeaderLengths =
    [
        6, 40, 40, 40, 8, 40, 20, 20, 10, 10,
        40, 40, 40, 40, 40, 40, 40, 40, 40, 40,
        40, 40, 40, 40, 13, 210, 4000
    ];

    private readonly TaktDbOptions _dbOptions;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly TaktMailClient _mail;

    public TaktMesAccdbImportService(TaktDbOptions dbOptions, TaktRuntimeSettings runtime, ITaktHostInfoService hostInfoService, TaktMailClient mail)
    {
        _dbOptions = dbOptions;
        _runtime = runtime;
        _hostInfoService = hostInfoService;
        _mail = mail;
    }

    public TaktAccdbImportOutcome Import(string fileName, DataTable table)
    {
        if (string.IsNullOrWhiteSpace(_runtime.ConnectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        var kind = KindOf(fileName);
        using var db = new TaktDbContext(_runtime.ConnectionString);
        db.InitDb(_dbOptions.InitDb);
        var client = db.Client;
        var now = DateTime.Now;
        var op = Fit(_hostInfoService.GetCurrent().UserDisplayName, 50);

        var inserted = 0;
        var updated = 0;
        var ecnNotices = new List<string>();
        client.Ado.BeginTran();
        try
        {
            (inserted, updated) = kind switch
            {
                AccdbKind.Header => UpsertHeaders(client, table, now, op, ecnNotices),
                AccdbKind.Line => UpsertLines(client, table, now, op),
                AccdbKind.Orders => UpsertOrders(client, table, now, op),
                AccdbKind.Serial => UpsertSerials(client, table, now, op),
                AccdbKind.Manhour => UpsertManhours(client, table, now, op),
                AccdbKind.Material => UpsertMaterials(client, table, now, op),
                AccdbKind.Model => UpsertModels(client, table, now, op),
                _ => throw new InvalidOperationException($"未实现的文件类型：{fileName}")
            };

            client.Ado.CommitTran();
        }
        catch
        {
            client.Ado.RollbackTran();
            throw;
        }

        var target = TargetOf(kind);
        var warning = string.Empty;
        foreach (var codes in ecnNotices)
        {
            var note = _mail.SendNewEcn(codes);
            if (!string.IsNullOrWhiteSpace(note))
                warning = string.IsNullOrWhiteSpace(warning) ? note : warning + note;
        }
        return new TaktAccdbImportOutcome
        {
            RowCount = kind == AccdbKind.Material ? CountHandledMaterials(table) : table.Rows.Count,
            Inserted = inserted,
            Updated = updated,
            Target = target,
            Warning = warning
        };
    }

    private static (int Inserted, int Updated) UpsertHeaders(ISqlSugarClient client, DataTable table, DateTime now, string op, List<string> ecnNotices)
    {
        RequireColumns(table, HeaderLengths.Length, "ec.accdb");
        var inserted = 0;
        var updated = 0;
        var seen = string.Empty;
        foreach (DataRow row in table.Rows)
        {
            var cells = ReadCells(row, HeaderLengths.Length);
            var code = Fit(cells[0], HeaderLengths[0]);
            if (code.Length == 0)
                continue;

            seen += code + ";";
            var matches = client.Queryable<TaktPpSapEcn>().Where(x => x.D_SAP_ZPABD_Z001 == code).ToList();
            if (matches.Count == 0)
            {
                var entity = new TaktPpSapEcn
                {
                    Guid = Guid.NewGuid(),
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                };
                ApplyHeader(entity, cells);
                client.Insertable(entity).ExecuteCommand();
                ecnNotices.Add(seen);
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                ApplyHeader(item, cells);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_ZPABD_Z001,
                        x.D_SAP_ZPABD_Z002,
                        x.D_SAP_ZPABD_Z003,
                        x.D_SAP_ZPABD_Z004,
                        x.D_SAP_ZPABD_Z005,
                        x.D_SAP_ZPABD_Z006,
                        x.D_SAP_ZPABD_Z007,
                        x.D_SAP_ZPABD_Z008,
                        x.D_SAP_ZPABD_Z009,
                        x.D_SAP_ZPABD_Z010,
                        x.D_SAP_ZPABD_Z011,
                        x.D_SAP_ZPABD_Z012,
                        x.D_SAP_ZPABD_Z013,
                        x.D_SAP_ZPABD_Z014,
                        x.D_SAP_ZPABD_Z015,
                        x.D_SAP_ZPABD_Z016,
                        x.D_SAP_ZPABD_Z017,
                        x.D_SAP_ZPABD_Z018,
                        x.D_SAP_ZPABD_Z019,
                        x.D_SAP_ZPABD_Z020,
                        x.D_SAP_ZPABD_Z021,
                        x.D_SAP_ZPABD_Z022,
                        x.D_SAP_ZPABD_Z023,
                        x.D_SAP_ZPABD_Z024,
                        x.D_SAP_ZPABD_Z025,
                        x.D_SAP_ZPABD_Z026,
                        x.D_SAP_ZPABD_Z027,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    private static (int Inserted, int Updated) UpsertLines(ISqlSugarClient client, DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 17, "ec_sub.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var code = Fit(CellText(row[0]).TrimEnd(), 6);
            var root = Fit(CellText(row[1]).TrimEnd(), 20);
            var parent = Fit(CellText(row[2]).TrimEnd(), 20);
            var oldMaterial = Fit(CellText(row[3]).TrimEnd(), 20);
            var oldPosition = Fit(CellText(row[6]).TrimEnd(), 120);
            var newMaterial = Fit(CellText(row[7]).TrimEnd(), 20);
            var newPosition = Fit(CellText(row[10]).TrimEnd(), 120);
            var bomNo = Fit(CellText(row[11]), 4);
            if (code.Length == 0)
                continue;

            var matches = client.Queryable<TaktPpSapEcnSub>()
                .Where(x =>
                    x.D_SAP_ZPABD_S001 == code
                    && x.D_SAP_ZPABD_S002 == root
                    && x.D_SAP_ZPABD_S003 == parent
                    && x.D_SAP_ZPABD_S004 == oldMaterial
                    && x.D_SAP_ZPABD_S007 == oldPosition
                    && x.D_SAP_ZPABD_S008 == newMaterial
                    && x.D_SAP_ZPABD_S011 == newPosition
                    && x.D_SAP_ZPABD_S012 == bomNo)
                .ToList();
            if (matches.Count == 0)
            {
                var entity = new TaktPpSapEcnSub
                {
                    Guid = Guid.NewGuid(),
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                };
                ApplyLine(entity, row);
                client.Insertable(entity).ExecuteCommand();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                ApplyLine(item, row);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                client.Updateable(item)
                    .UpdateColumns(x => new
                    {
                        x.D_SAP_ZPABD_S001,
                        x.D_SAP_ZPABD_S002,
                        x.D_SAP_ZPABD_S003,
                        x.D_SAP_ZPABD_S004,
                        x.D_SAP_ZPABD_S005,
                        x.D_SAP_ZPABD_S006,
                        x.D_SAP_ZPABD_S007,
                        x.D_SAP_ZPABD_S008,
                        x.D_SAP_ZPABD_S009,
                        x.D_SAP_ZPABD_S010,
                        x.D_SAP_ZPABD_S011,
                        x.D_SAP_ZPABD_S012,
                        x.D_SAP_ZPABD_S013,
                        x.D_SAP_ZPABD_S014,
                        x.D_SAP_ZPABD_S015,
                        x.D_SAP_ZPABD_S016,
                        x.D_SAP_ZPABD_S017,
                        x.IsDelete,
                        x.Modifier,
                        x.ModifyTime
                    })
                    .ExecuteCommand();
            }

            updated++;
        }

        return (inserted, updated);
    }

    private static void ApplyHeader(TaktPpSapEcn entity, string[] cells)
    {
        entity.D_SAP_ZPABD_Z001 = Fit(cells[0], HeaderLengths[0]);
        entity.D_SAP_ZPABD_Z002 = Fit(cells[1], HeaderLengths[1]);
        entity.D_SAP_ZPABD_Z003 = Fit(cells[2], HeaderLengths[2]);
        entity.D_SAP_ZPABD_Z004 = Fit(cells[3], HeaderLengths[3]);
        entity.D_SAP_ZPABD_Z005 = Fit(cells[4], HeaderLengths[4]);
        entity.D_SAP_ZPABD_Z006 = Fit(cells[5], HeaderLengths[5]);
        entity.D_SAP_ZPABD_Z007 = Fit(cells[6], HeaderLengths[6]);
        entity.D_SAP_ZPABD_Z008 = Fit(cells[7], HeaderLengths[7]);
        entity.D_SAP_ZPABD_Z009 = Fit(cells[8], HeaderLengths[8]);
        entity.D_SAP_ZPABD_Z010 = Fit(cells[9], HeaderLengths[9]);
        entity.D_SAP_ZPABD_Z011 = Fit(cells[10], HeaderLengths[10]);
        entity.D_SAP_ZPABD_Z012 = Fit(cells[11], HeaderLengths[11]);
        entity.D_SAP_ZPABD_Z013 = Fit(cells[12], HeaderLengths[12]);
        entity.D_SAP_ZPABD_Z014 = Fit(cells[13], HeaderLengths[13]);
        entity.D_SAP_ZPABD_Z015 = Fit(cells[14], HeaderLengths[14]);
        entity.D_SAP_ZPABD_Z016 = Fit(cells[15], HeaderLengths[15]);
        entity.D_SAP_ZPABD_Z017 = Fit(cells[16], HeaderLengths[16]);
        entity.D_SAP_ZPABD_Z018 = Fit(cells[17], HeaderLengths[17]);
        entity.D_SAP_ZPABD_Z019 = Fit(cells[18], HeaderLengths[18]);
        entity.D_SAP_ZPABD_Z020 = Fit(cells[19], HeaderLengths[19]);
        entity.D_SAP_ZPABD_Z021 = Fit(cells[20], HeaderLengths[20]);
        entity.D_SAP_ZPABD_Z022 = Fit(cells[21], HeaderLengths[21]);
        entity.D_SAP_ZPABD_Z023 = Fit(cells[22], HeaderLengths[22]);
        entity.D_SAP_ZPABD_Z024 = Fit(cells[23], HeaderLengths[23]);
        entity.D_SAP_ZPABD_Z025 = Fit(cells[24], HeaderLengths[24]);
        entity.D_SAP_ZPABD_Z026 = Fit(cells[25], HeaderLengths[25]);
        entity.D_SAP_ZPABD_Z027 = Fit(cells[26], HeaderLengths[26]);
    }

    private static void ApplyLine(TaktPpSapEcnSub entity, DataRow row)
    {
        entity.D_SAP_ZPABD_S001 = Fit(CellText(row[0]).TrimEnd(), 6);
        entity.D_SAP_ZPABD_S002 = Fit(CellText(row[1]).TrimEnd(), 20);
        entity.D_SAP_ZPABD_S003 = Fit(CellText(row[2]).TrimEnd(), 20);
        entity.D_SAP_ZPABD_S004 = Fit(CellText(row[3]).TrimEnd(), 20);
        entity.D_SAP_ZPABD_S005 = Fit(CellText(row[4]), 40);
        entity.D_SAP_ZPABD_S006 = CellDecimal(row[5]);
        entity.D_SAP_ZPABD_S007 = Fit(CellText(row[6]).TrimEnd(), 120);
        entity.D_SAP_ZPABD_S008 = Fit(CellText(row[7]).TrimEnd(), 20);
        entity.D_SAP_ZPABD_S009 = Fit(CellText(row[8]), 40);
        entity.D_SAP_ZPABD_S010 = CellDecimal(row[9]);
        entity.D_SAP_ZPABD_S011 = Fit(CellText(row[10]).TrimEnd(), 120);
        entity.D_SAP_ZPABD_S012 = Fit(CellText(row[11]), 4);
        entity.D_SAP_ZPABD_S013 = Fit(CellText(row[12]), 4);
        entity.D_SAP_ZPABD_S014 = Fit(CellText(row[13]), 4);
        entity.D_SAP_ZPABD_S015 = Fit(CellText(row[14]), 4);
        entity.D_SAP_ZPABD_S016 = Fit(CellText(row[15]), 4);
        entity.D_SAP_ZPABD_S017 = Fit(CellText(row[16]), 8);
    }

    private static AccdbKind KindOf(string fileName)
    {
        if (fileName.Equals("ec.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Header;
        if (fileName.Equals("ec_sub.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Line;
        if (fileName.Equals("order.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Orders;
        if (fileName.Equals("serial.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Serial;
        if (fileName.Equals("st.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Manhour;
        if (fileName.Equals("item.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Material;
        if (fileName.Equals("model.accdb", StringComparison.OrdinalIgnoreCase))
            return AccdbKind.Model;
        throw new InvalidOperationException(
            $"不上传的文件：{fileName}。可处理 item.accdb、ec.accdb、ec_sub.accdb、order.accdb、serial.accdb、st.accdb、model.accdb。");
    }

    private static string TargetOf(AccdbKind kind)
        => kind switch
        {
            AccdbKind.Header => "PP_SapEcn",
            AccdbKind.Line => "PP_SapEcnSub",
            AccdbKind.Orders => "PP_SapOrders",
            AccdbKind.Serial => "PP_SapOrderSerial",
            AccdbKind.Manhour => "PP_SapManhour",
            AccdbKind.Material => "PP_SapMaterial",
            AccdbKind.Model => "PP_SapModelDest",
            _ => throw new InvalidOperationException("未知上传目标。")
        };

    private static void RequireColumns(DataTable table, int expected, string fileName)
    {
        if (table.Columns.Count == expected)
            return;

        var names = string.Join(", ", table.Columns.Cast<DataColumn>().Select(x => x.ColumnName));
        throw new InvalidOperationException(
            $"{fileName} 列数为 {table.Columns.Count}，目标表需要 {expected} 列。实际列：{names}");
    }

    private static string[] ReadCells(DataRow row, int count)
    {
        var cells = new string[count];
        for (var i = 0; i < count; i++)
            cells[i] = CellText(row[i]);
        return cells;
    }

    private static string CellText(object? value)
    {
        if (value is null || value == DBNull.Value)
            return string.Empty;
        if (value is DateTime date)
            return date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        return Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
    }

    private static decimal CellDecimal(object? value)
    {
        if (value is decimal dec)
            return dec;
        if (value is double dbl)
            return Convert.ToDecimal(dbl);
        if (value is float flt)
            return Convert.ToDecimal(flt);
        if (value is int i)
            return i;
        if (value is long l)
            return l;

        var text = CellText(value);
        if (text.Length == 0)
            return 0m;
        if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            return parsed;
        if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out parsed))
            return parsed;
        throw new InvalidOperationException($"无法解析数量：{text}");
    }

    private static int CellInt(object? value)
    {
        if (value is int i)
            return i;
        if (value is short s)
            return s;
        if (value is long l)
            return checked((int)l);
        if (value is decimal dec)
            return (int)dec;
        if (value is double dbl)
            return (int)dbl;
        if (value is float flt)
            return (int)flt;

        var text = CellText(value);
        if (text.Length == 0)
            return 0;
        if (int.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            return parsed;
        if (int.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out parsed))
            return parsed;
        if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var number))
            return (int)number;
        throw new InvalidOperationException($"无法解析整数：{text}");
    }

    private static string Fit(string? value, int maxLength)
    {
        var text = value?.Trim() ?? string.Empty;
        return text.Length <= maxLength ? text : text[..maxLength];
    }

    private enum AccdbKind
    {
        Header,
        Line,
        Orders,
        Serial,
        Manhour,
        Material,
        Model
    }
}
