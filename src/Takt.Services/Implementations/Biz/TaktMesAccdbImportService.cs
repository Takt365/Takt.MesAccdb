// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktMesAccdbImportService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：将 accdb 写入既有 Sap_Data 表。不建表、不改表。 ec.accdb / ec_sub.accdb 仍按设变号写入 PP_SapEcn / PP_SapEcnSub。 order / serial / st / item / model 写入工单、序列号、工时、物料、机种仕向。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Globalization;
using SqlSugar;
using Takt.Services.Validators;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;

using Takt.Models.Ports;
using Takt.Models.Helpers;
using Takt.Models.Common;

namespace Takt.Services.Implementations.Biz;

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

    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktPpSapEcn> _ecnRepository;
    private readonly ITaktRepository<TaktPpSapEcnSub> _ecnSubRepository;
    private readonly ITaktRepository<TaktPpSapOrders> _ordersRepository;
    private readonly ITaktRepository<TaktPpSapOrderSerial> _orderSerialRepository;
    private readonly ITaktRepository<TaktPpSapManhour> _manhourRepository;
    private readonly ITaktRepository<TaktPpSapMaterial> _materialRepository;
    private readonly ITaktRepository<TaktPpSapModelDest> _modelDestRepository;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;
    private readonly ITaktMailClient _mail;

    /// <summary>
    /// 构造导入服务。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="runtime">
    /// 运行配置。
    /// </param>
    /// <param name="hostInfoService">
    /// 本机信息服务。
    /// </param>
    /// <param name="mail">
    /// 邮件客户端。
    /// </param>
    /// <param name="ecnRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="ecnSubRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="ordersRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="orderSerialRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="manhourRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="materialRepository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="modelDestRepository">
    /// 通用实体仓储。
    /// </param>
    public TaktMesAccdbImportService(TaktDbOptions dbOptions, ITaktDbContext dbContext, TaktRuntimeSettings runtime, ITaktHostInfoService hostInfoService, ITaktMailClient mail, ITaktRepository<TaktPpSapEcn> ecnRepository, ITaktRepository<TaktPpSapEcnSub> ecnSubRepository, ITaktRepository<TaktPpSapOrders> ordersRepository, ITaktRepository<TaktPpSapOrderSerial> orderSerialRepository, ITaktRepository<TaktPpSapManhour> manhourRepository, ITaktRepository<TaktPpSapMaterial> materialRepository, ITaktRepository<TaktPpSapModelDest> modelDestRepository)
    {
        _dbOptions = dbOptions;
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _ecnRepository = ecnRepository ?? throw new ArgumentNullException(nameof(ecnRepository));
        _ecnSubRepository = ecnSubRepository ?? throw new ArgumentNullException(nameof(ecnSubRepository));
        _ordersRepository = ordersRepository ?? throw new ArgumentNullException(nameof(ordersRepository));
        _orderSerialRepository = orderSerialRepository ?? throw new ArgumentNullException(nameof(orderSerialRepository));
        _manhourRepository = manhourRepository ?? throw new ArgumentNullException(nameof(manhourRepository));
        _materialRepository = materialRepository ?? throw new ArgumentNullException(nameof(materialRepository));
        _modelDestRepository = modelDestRepository ?? throw new ArgumentNullException(nameof(modelDestRepository));
        _runtime = runtime;
        _hostInfoService = hostInfoService;
        _mail = mail;
    }

    /// <summary>
    /// 将一张 accdb 表写入对应业务表，并返回实际同步统计。
    /// </summary>
    /// <param name="fileName">
    /// 逻辑文件名，例如 order.accdb。
    /// </param>
    /// <param name="table">
    /// 源表全部行。
    /// </param>
    /// <returns>
    /// 同步行数、新增行数与更新行数。新增与更新之和等于同步行数。
    /// </returns>
    public TaktAccdbImportDto Import(string fileName, DataTable table)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

        var kind = KindOf(fileName);
        _dbContext.InitDb(_dbOptions.InitDb);
        var now = DateTime.Now;
        var op = Fit(_hostInfoService.GetCurrent().UserDisplayName, 50);

        var inserted = 0;
        var updated = 0;
        var h100Inserted = 0;
        var h100Updated = 0;
        var ecnNotices = new List<string>();
        _ecnRepository.BeginTran();
        try
        {
            if (kind == AccdbKind.Material)
            {
                (inserted, updated, h100Inserted, h100Updated) = UpsertMaterials(table, now, op);
            }
            else
            {
                (inserted, updated) = kind switch
                {
                    AccdbKind.Header => UpsertHeaders(table, now, op, ecnNotices),
                    AccdbKind.Line => UpsertLines(table, now, op),
                    AccdbKind.Orders => UpsertOrders(table, now, op),
                    AccdbKind.Serial => UpsertSerials(table, now, op),
                    AccdbKind.Manhour => UpsertManhours(table, now, op),
                    AccdbKind.Model => UpsertModels(table, now, op),
                    _ => throw new InvalidOperationException(TaktUiRuntime.Fill(
                        "ui.text.unimplementedfiletypefilename.message",
                        ("fileName", fileName)))
                };
            }

            _ecnRepository.CommitTran();
        }
        catch
        {
            _ecnRepository.RollbackTran();
            throw;
        }

        var handled = CountHandledRows(kind, table);
        EnsureSyncCounts(fileName, handled, inserted, updated);
        var h100Handled = h100Inserted + h100Updated;
        if (kind == AccdbKind.Material)
            EnsureSyncCounts(fileName + " H100", h100Handled, h100Inserted, h100Updated);

        var target = TargetOf(kind);
        var warning = string.Empty;
        foreach (var codes in ecnNotices)
        {
            var note = _mail.SendNewEcn(codes);
            if (!TaktStringHelper.IsNullOrWhiteSpace(note))
                warning = TaktStringHelper.IsNullOrWhiteSpace(warning) ? note : warning + note;
        }
        return new TaktAccdbImportDto
        {
            RowCount = handled,
            Inserted = inserted,
            Updated = updated,
            H100RowCount = h100Handled,
            H100Inserted = h100Inserted,
            H100Updated = h100Updated,
            Target = target,
            Warning = warning
        };
    }

    /// <summary>
    /// 按设变号写入 PP_SapEcn。设变号为空的行不写入、不计数。
    /// </summary>
    /// <param name="table">
    /// ec.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <param name="ecnNotices">
    /// 新增设变号通知内容。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。
    /// </returns>
    private (int Inserted, int Updated) UpsertHeaders(DataTable table, DateTime now, string op, List<string> ecnNotices)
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
            var matches = _ecnRepository.GetListAsync(x => x.D_SAP_ZPABD_Z001 == code, true).GetAwaiter().GetResult();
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
                TaktDtoValidator.EnsureEntityValid<TaktPpSapEcnImportDto>(entity);
                _ecnRepository.CreateAsync(entity).GetAwaiter().GetResult();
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
                TaktDtoValidator.EnsureEntityValid<TaktPpSapEcnImportDto>(item);
                _ecnRepository.UpdateAsync(item).GetAwaiter().GetResult();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// 按多键写入 PP_SapEcnSub。设变号为空的行不写入、不计数。
    /// </summary>
    /// <param name="table">
    /// ec_sub.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。
    /// </returns>
    private (int Inserted, int Updated) UpsertLines(DataTable table, DateTime now, string op)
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

            var matches = _ecnSubRepository.GetListAsync(x =>
                    x.D_SAP_ZPABD_S001 == code
                    && x.D_SAP_ZPABD_S002 == root
                    && x.D_SAP_ZPABD_S003 == parent
                    && x.D_SAP_ZPABD_S004 == oldMaterial
                    && x.D_SAP_ZPABD_S007 == oldPosition
                    && x.D_SAP_ZPABD_S008 == newMaterial
                    && x.D_SAP_ZPABD_S011 == newPosition
                    && x.D_SAP_ZPABD_S012 == bomNo, true).GetAwaiter().GetResult();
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
                TaktDtoValidator.EnsureEntityValid<TaktPpSapEcnSubImportDto>(entity);
                _ecnSubRepository.CreateAsync(entity).GetAwaiter().GetResult();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                ApplyLine(item, row);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                TaktDtoValidator.EnsureEntityValid<TaktPpSapEcnSubImportDto>(item);
                _ecnSubRepository.UpdateAsync(item).GetAwaiter().GetResult();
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
        throw new InvalidOperationException(TaktUiRuntime.Fill(
            "ui.text.filenottobeuploadedfilenamecanhandleitemb3e2b9.message",
            ("fileName", fileName)));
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
            _ => throw new InvalidOperationException("ui.text.unknownuploaddestination.message")
        };

    /// <summary>
    /// 统计本次实际同步的源行数。
    /// </summary>
    /// <param name="kind">
    /// 文件种类。
    /// </param>
    /// <param name="table">
    /// 源表。
    /// </param>
    /// <returns>
    /// 参与新增或更新的源行数。空行不计入。
    /// 除 item 外，有工厂列的文件只计 C100。item 只计工厂 C100。
    /// </returns>
    private static int CountHandledRows(AccdbKind kind, DataTable table)
        => kind switch
        {
            AccdbKind.Header => CountCodedRows(table, HeaderLengths[0]),
            AccdbKind.Line => CountCodedRows(table, 6),
            AccdbKind.Orders => CountC100Orders(table),
            AccdbKind.Serial => CountC100Serials(table),
            AccdbKind.Manhour => CountC100Manhours(table),
            AccdbKind.Material => CountC100Materials(table),
            AccdbKind.Model => CountHandledModels(table),
            _ => table.Rows.Count
        };

    /// <summary>
    /// 统计第 1 列设变号非空的行。
    /// </summary>
    /// <param name="table">
    /// 源表。
    /// </param>
    /// <param name="maxLength">
    /// 设变号最大长度。
    /// </param>
    /// <returns>
    /// 设变号非空行数。
    /// </returns>
    private static int CountCodedRows(DataTable table, int maxLength)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (Fit(CellText(row[0]).TrimEnd(), maxLength).Length > 0)
                count++;
        }

        return count;
    }

    /// <summary>
    /// 核对新增与更新之和等于实际同步行数。
    /// </summary>
    /// <param name="fileName">
    /// 逻辑文件名。
    /// </param>
    /// <param name="handled">
    /// 实际同步行数。
    /// </param>
    /// <param name="inserted">
    /// 新增行数。
    /// </param>
    /// <param name="updated">
    /// 更新行数。
    /// </param>
    private static void EnsureSyncCounts(string fileName, int handled, int inserted, int updated)
    {
        if (inserted + updated == handled)
            return;

        throw new InvalidOperationException(
            fileName + " 同步计数不一致：同步 " + handled + "，新增 " + inserted + "，更新 " + updated + "。");
    }

    /// <summary>
    /// 校验源表列数。
    /// </summary>
    /// <param name="table">
    /// 源表。
    /// </param>
    /// <param name="expected">
    /// 期望列数。
    /// </param>
    /// <param name="fileName">
    /// 逻辑文件名。
    /// </param>
    private static void RequireColumns(DataTable table, int expected, string fileName)
    {
        if (table.Columns.Count == expected)
            return;

        var names = string.Join(", ", table.Columns.Cast<DataColumn>().Select(x => x.ColumnName));
        throw new InvalidOperationException(TaktUiRuntime.Fill(
            "ui.text.thenumberoffilenamecolumnsistablecolumns8f2991.message",
            ("fileName", fileName),
            ("table.Columns.Count", table.Columns.Count.ToString()),
            ("expected", expected.ToString()),
            ("names", names)));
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
            return TaktDateHelper.FormatCompactDate(date, CultureInfo.InvariantCulture);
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
        throw new InvalidOperationException(TaktUiRuntime.Fill(
            "ui.text.unabletoparsequantitytext.message",
            ("text", text)));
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
        throw new InvalidOperationException(TaktUiRuntime.Fill(
            "ui.text.unabletoparseintegertext.message",
            ("text", text)));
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
