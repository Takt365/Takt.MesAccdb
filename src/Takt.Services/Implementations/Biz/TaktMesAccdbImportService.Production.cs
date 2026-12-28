// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktMesAccdbImportService.Production.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：order / serial / st / item / model 写入既有生产表。空行不写入。除 item 外只处理工厂 C100。item 的 C100 全量写入，H100 只覆盖检查标识。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using SqlSugar;
using Takt.Models.Dtos.Biz;
using Takt.Services.Validators;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Services.Implementations.Biz;

public sealed partial class TaktMesAccdbImportService
{
    /// <summary>
    /// order.accdb → PP_SapOrders。只处理工厂 C100。已有工单号+物料则全量更新 C001–C009。没有则新增全量。
    /// </summary>
    /// <param name="table">
    /// order.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。每一条 C100 源行计一次。
    /// </returns>
    private (int Inserted, int Updated) UpsertOrders(DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 9, "order.accdb");
        var rows = new List<TaktPpSapOrders>();
        foreach (DataRow row in table.Rows)
        {
            var mapped = MapOrder(row);
            if (IsC100Order(mapped))
                rows.Add(mapped);
        }

        var existing = _ordersRepository.GetListAsync(x => x.IsDelete >= 0, true).GetAwaiter().GetResult();
        var byKey = GroupOrders(existing);
        var inserted = 0;
        var updated = 0;
        foreach (var row in rows)
        {
            var key = OrderKey(row.D_SAP_COOIS_C002, row.D_SAP_COOIS_C003);
            if (byKey.TryGetValue(key, out var matches) && matches.Count > 0)
            {
                foreach (var item in matches)
                {
                    item.D_SAP_COOIS_C001 = row.D_SAP_COOIS_C001;
                    item.D_SAP_COOIS_C002 = row.D_SAP_COOIS_C002;
                    item.D_SAP_COOIS_C003 = row.D_SAP_COOIS_C003;
                    item.D_SAP_COOIS_C004 = row.D_SAP_COOIS_C004;
                    item.D_SAP_COOIS_C005 = row.D_SAP_COOIS_C005;
                    item.D_SAP_COOIS_C006 = row.D_SAP_COOIS_C006;
                    item.D_SAP_COOIS_C007 = row.D_SAP_COOIS_C007;
                    item.D_SAP_COOIS_C008 = row.D_SAP_COOIS_C008;
                    item.D_SAP_COOIS_C009 = row.D_SAP_COOIS_C009;
                    item.IsDelete = 0;
                    item.Modifier = op;
                    item.ModifyTime = now;
                    TaktDtoValidator.EnsureEntityValid<TaktPpSapOrdersImportDto>(item);
                    _ordersRepository.UpdateAsync(item).GetAwaiter().GetResult();
                }

                updated++;
                continue;
            }

            StampNewOrder(row, now, op);
            TaktDtoValidator.EnsureEntityValid<TaktPpSapOrdersImportDto>(row);
            _ordersRepository.CreateAsync(row).GetAwaiter().GetResult();
            byKey[key] = [row];
            inserted++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// serial.accdb 第 1 列跳过，其后 4 列对应 C001–C004。只处理工厂 C100。空行不写入。工单+物料+序列号已存在则全量更新，否则新增全量。
    /// </summary>
    /// <param name="table">
    /// serial.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。每一条 C100 非空源行计一次。
    /// </returns>
    private (int Inserted, int Updated) UpsertSerials(DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 5, "serial.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var plant = Fit(CellText(row[1]), 4);
            var orderNo = Fit(CellText(row[2]), 10);
            var material = Fit(CellText(row[3]), 20);
            var serial = Fit(CellText(row[4]), 40);
            if (!IsC100Serial(plant, orderNo, serial))
                continue;

            var matches = _orderSerialRepository.GetListAsync(x =>
                    x.D_SAP_SER05_C002 == orderNo
                    && x.D_SAP_SER05_C003 == material
                    && x.D_SAP_SER05_C004 == serial, true).GetAwaiter().GetResult();
            if (matches.Count == 0)
            {
                var serialEntity = new TaktPpSapOrderSerial
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_SER05_C001 = plant,
                    D_SAP_SER05_C002 = orderNo,
                    D_SAP_SER05_C003 = material,
                    D_SAP_SER05_C004 = serial,
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                };
                TaktDtoValidator.EnsureEntityValid<TaktPpSapOrderSerialImportDto>(serialEntity);
                _orderSerialRepository.CreateAsync(serialEntity).GetAwaiter().GetResult();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_SER05_C001 = plant;
                item.D_SAP_SER05_C002 = orderNo;
                item.D_SAP_SER05_C003 = material;
                item.D_SAP_SER05_C004 = serial;
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                TaktDtoValidator.EnsureEntityValid<TaktPpSapOrderSerialImportDto>(item);
                _orderSerialRepository.UpdateAsync(item).GetAwaiter().GetResult();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// st.accdb → PP_SapManhour。只处理工厂 C100。空行不写入。键为物料 + 工作中心。已存在则全量更新 Z001–Z008，否则新增全量。
    /// </summary>
    /// <param name="table">
    /// st.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。每一条 C100 非空源行计一次。
    /// </returns>
    private (int Inserted, int Updated) UpsertManhours(DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 8, "st.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var plant = Fit(CellText(row[0]), 4);
            var material = Fit(CellText(row[1]), 20);
            var center = Fit(CellText(row[2]), 10);
            if (!IsC100Manhour(plant, material))
                continue;

            var matches = _manhourRepository.GetListAsync(x => x.D_SAP_ZPBLD_Z002 == material && x.D_SAP_ZPBLD_Z003 == center, true).GetAwaiter().GetResult();
            if (matches.Count == 0)
            {
                var manhourEntity = new TaktPpSapManhour
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_ZPBLD_Z001 = plant,
                    D_SAP_ZPBLD_Z002 = material,
                    D_SAP_ZPBLD_Z003 = center,
                    D_SAP_ZPBLD_Z004 = Fit(CellText(row[3]), 40),
                    D_SAP_ZPBLD_Z005 = CellDecimal(row[4]),
                    D_SAP_ZPBLD_Z006 = Fit(CellText(row[5]), 1),
                    D_SAP_ZPBLD_Z007 = CellDecimal(row[6]),
                    D_SAP_ZPBLD_Z008 = Fit(CellText(row[7]), 3),
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                };
                TaktDtoValidator.EnsureEntityValid<TaktPpSapManhourImportDto>(manhourEntity);
                _manhourRepository.CreateAsync(manhourEntity).GetAwaiter().GetResult();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_ZPBLD_Z001 = plant;
                item.D_SAP_ZPBLD_Z002 = material;
                item.D_SAP_ZPBLD_Z003 = center;
                item.D_SAP_ZPBLD_Z004 = Fit(CellText(row[3]), 40);
                item.D_SAP_ZPBLD_Z005 = CellDecimal(row[4]);
                item.D_SAP_ZPBLD_Z006 = Fit(CellText(row[5]), 1);
                item.D_SAP_ZPBLD_Z007 = CellDecimal(row[6]);
                item.D_SAP_ZPBLD_Z008 = Fit(CellText(row[7]), 3);
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                TaktDtoValidator.EnsureEntityValid<TaktPpSapManhourImportDto>(item);
                _manhourRepository.UpdateAsync(item).GetAwaiter().GetResult();
            }

            updated++;
        }

        return (inserted, updated);
    }

    /// <summary>
    /// item.accdb 第 1 列跳过，其后 34 列对应 Z001–Z034。
    /// C100 全量处理：按物料全量更新 Z001–Z034 并补新增。空行不写入。
    /// 同物料若还有 H100 行，C100 全量写完后再用 H100 的検査中在庫登録覆盖 C100 的 D_SAP_ZCA1D_Z019。
    /// H100 不新增；目标库没有该 C100 物料则跳过。H100 覆盖单独计入更新。
    /// </summary>
    /// <param name="table">
    /// item.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// C100 新增、C100 更新、H100 新增、H100 更新。H100 新增固定为 0。
    /// </returns>
    private (int Inserted, int Updated, int H100Inserted, int H100Updated) UpsertMaterials(DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 35, "item.accdb");
        var rows = new List<TaktPpSapMaterial>();
        foreach (DataRow row in table.Rows)
            rows.Add(MapMaterial(row));

        var existing = _materialRepository.GetListAsync(x => x.IsDelete >= 0, true).GetAwaiter().GetResult();
        var byMaterial = GroupMaterials(existing);
        var inserted = 0;
        var updated = 0;
        foreach (var row in rows.Where(IsC100Material))
        {
            if (byMaterial.TryGetValue(row.D_SAP_ZCA1D_Z002, out var matches) && matches.Count > 0)
            {
                foreach (var item in matches)
                {
                    ApplyMaterial(item, row);
                    item.IsDelete = 0;
                    item.Modifier = op;
                    item.ModifyTime = now;
                    TaktDtoValidator.EnsureEntityValid<TaktPpSapMaterialImportDto>(item);
                    _materialRepository.UpdateAsync(item).GetAwaiter().GetResult();
                }

                updated++;
                continue;
            }

            StampNewMaterial(row, now, op);
            TaktDtoValidator.EnsureEntityValid<TaktPpSapMaterialImportDto>(row);
            _materialRepository.CreateAsync(row).GetAwaiter().GetResult();
            byMaterial[row.D_SAP_ZCA1D_Z002] = [row];
            inserted++;
        }

        var h100Updated = 0;
        foreach (var row in rows.Where(IsH100Material))
        {
            if (!byMaterial.TryGetValue(row.D_SAP_ZCA1D_Z002, out var matches) || matches.Count == 0)
                continue;

            var patched = false;
            foreach (var item in matches.Where(x => x.D_SAP_ZCA1D_Z001 == "C100"))
            {
                item.D_SAP_ZCA1D_Z019 = row.D_SAP_ZCA1D_Z019;
                TaktDtoValidator.EnsureEntityValid<TaktPpSapMaterialImportDto>(item);
                _materialRepository.UpdateAsync(item).GetAwaiter().GetResult();
                patched = true;
            }

            if (patched)
                h100Updated++;
        }

        return (inserted, updated, 0, h100Updated);
    }

    /// <summary>
    /// model.accdb 第 1 列跳过，其后 3 列对应物料、机种、仕向。空行不写入。物料已存在则全量更新，否则新增全量。
    /// </summary>
    /// <param name="table">
    /// model.accdb 源表。
    /// </param>
    /// <param name="now">
    /// 本次写入时间。
    /// </param>
    /// <param name="op">
    /// 操作人，截断到 50 字符。
    /// </param>
    /// <returns>
    /// 新增行数与更新行数。每一条物料非空的源行计一次。
    /// </returns>
    private (int Inserted, int Updated) UpsertModels(DataTable table, DateTime now, string op)
    {
        RequireColumns(table, 4, "model.accdb");
        var inserted = 0;
        var updated = 0;
        foreach (DataRow row in table.Rows)
        {
            var material = Fit(CellText(row[1]), 20);
            var model = Fit(CellText(row[2]), 40);
            var dest = Fit(CellText(row[3]), 40);
            if (IsBlank(material))
                continue;

            var matches = _modelDestRepository.GetListAsync(x => x.D_SAP_DEST_Z001 == material, true).GetAwaiter().GetResult();
            if (matches.Count == 0)
            {
                var modelEntity = new TaktPpSapModelDest
                {
                    Guid = Guid.NewGuid(),
                    D_SAP_DEST_Z001 = material,
                    D_SAP_DEST_Z002 = model,
                    D_SAP_DEST_Z003 = dest,
                    IsDelete = 0,
                    Creator = op,
                    CreateTime = now,
                    Modifier = null,
                    ModifyTime = null
                };
                TaktDtoValidator.EnsureEntityValid<TaktPpSapModelDestImportDto>(modelEntity);
                _modelDestRepository.CreateAsync(modelEntity).GetAwaiter().GetResult();
                inserted++;
                continue;
            }

            foreach (var item in matches)
            {
                item.D_SAP_DEST_Z001 = material;
                item.D_SAP_DEST_Z002 = model;
                item.D_SAP_DEST_Z003 = dest;
                item.IsDelete = 0;
                item.Modifier = op;
                item.ModifyTime = now;
                TaktDtoValidator.EnsureEntityValid<TaktPpSapModelDestImportDto>(item);
                _modelDestRepository.UpdateAsync(item).GetAwaiter().GetResult();
            }

            updated++;
        }

        return (inserted, updated);
    }

    private static TaktPpSapOrders MapOrder(DataRow row)
        => new()
        {
            D_SAP_COOIS_C001 = Fit(CellText(row[0]), 4),
            D_SAP_COOIS_C002 = Fit(CellText(row[1]), 10),
            D_SAP_COOIS_C003 = Fit(CellText(row[2]), 20),
            D_SAP_COOIS_C004 = Fit(CellText(row[3]), 100),
            D_SAP_COOIS_C005 = CellDecimal(row[4]),
            D_SAP_COOIS_C006 = CellDecimal(row[5]),
            D_SAP_COOIS_C007 = Fit(CellText(row[6]), 8),
            D_SAP_COOIS_C008 = Fit(CellText(row[7]), 10),
            D_SAP_COOIS_C009 = Fit(CellText(row[8]), 5)
        };

    /// <summary>
    /// 判断工单是否为可同步的 C100 非空行。
    /// </summary>
    /// <param name="row">
    /// 已映射工单。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且工单号、物料均非空时为 true。
    /// </returns>
    private static bool IsC100Order(TaktPpSapOrders row)
        => row.D_SAP_COOIS_C001 == "C100"
            && !IsBlank(row.D_SAP_COOIS_C002)
            && !IsBlank(row.D_SAP_COOIS_C003);

    /// <summary>
    /// 判断序列号是否为可同步的 C100 非空行。
    /// </summary>
    /// <param name="plant">
    /// 工厂。
    /// </param>
    /// <param name="orderNo">
    /// 工单号。
    /// </param>
    /// <param name="serial">
    /// 序列号。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且工单号、序列号均非空时为 true。
    /// </returns>
    private static bool IsC100Serial(string plant, string orderNo, string serial)
        => plant == "C100" && !IsBlank(orderNo) && !IsBlank(serial);

    /// <summary>
    /// 判断工时是否为可同步的 C100 非空行。
    /// </summary>
    /// <param name="plant">
    /// 工厂。
    /// </param>
    /// <param name="material">
    /// 物料。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且物料非空时为 true。
    /// </returns>
    private static bool IsC100Manhour(string plant, string material)
        => plant == "C100" && !IsBlank(material);

    /// <summary>
    /// 判断物料是否为可同步的 C100 非空行。
    /// </summary>
    /// <param name="row">
    /// 已映射物料。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且物料号非空时为 true。
    /// </returns>
    private static bool IsC100Material(TaktPpSapMaterial row)
        => row.D_SAP_ZCA1D_Z001 == "C100" && !IsBlank(row.D_SAP_ZCA1D_Z002);

    /// <summary>
    /// 判断物料是否为可同步的 H100 非空行。
    /// </summary>
    /// <param name="row">
    /// 已映射物料。
    /// </param>
    /// <returns>
    /// 工厂为 H100 且物料号非空时为 true。
    /// </returns>
    private static bool IsH100Material(TaktPpSapMaterial row)
        => row.D_SAP_ZCA1D_Z001 == "H100" && !IsBlank(row.D_SAP_ZCA1D_Z002);

    /// <summary>
    /// 判断文本是否为空。
    /// </summary>
    /// <param name="text">
    /// 待判断文本。
    /// </param>
    /// <returns>
    /// 空或空白时为 true。
    /// </returns>
    private static bool IsBlank(string? text)
        => string.IsNullOrWhiteSpace(text);

    /// <summary>
    /// 统计工厂 C100 的非空工单行。
    /// </summary>
    /// <param name="table">
    /// order.accdb 源表。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且工单号、物料均非空的行数。
    /// </returns>
    private static int CountC100Orders(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (IsC100Order(MapOrder(row)))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 统计工厂 C100 的非空序列号行。
    /// </summary>
    /// <param name="table">
    /// serial.accdb 源表。第 1 列跳过。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且工单号、序列号均非空的行数。
    /// </returns>
    private static int CountC100Serials(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (IsC100Serial(Fit(CellText(row[1]), 4), Fit(CellText(row[2]), 10), Fit(CellText(row[4]), 40)))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 统计工厂 C100 的非空工时行。
    /// </summary>
    /// <param name="table">
    /// st.accdb 源表。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且物料非空的行数。
    /// </returns>
    private static int CountC100Manhours(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (IsC100Manhour(Fit(CellText(row[0]), 4), Fit(CellText(row[1]), 20)))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 统计工厂 C100 的全部非空物料行。
    /// </summary>
    /// <param name="table">
    /// item.accdb 源表。第 1 列跳过。
    /// </param>
    /// <returns>
    /// 工厂为 C100 且物料号非空的行数。
    /// </returns>
    private static int CountC100Materials(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (IsC100Material(MapMaterial(row)))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 统计物料号非空的机种仕向行。
    /// </summary>
    /// <param name="table">
    /// model.accdb 源表。第 1 列跳过。
    /// </param>
    /// <returns>
    /// 物料号非空的行数。
    /// </returns>
    private static int CountHandledModels(DataTable table)
    {
        var count = 0;
        foreach (DataRow row in table.Rows)
        {
            if (!IsBlank(Fit(CellText(row[1]), 20)))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 按工单号+物料分组已有工单。
    /// </summary>
    /// <param name="rows">
    /// 目标库工单。
    /// </param>
    /// <returns>
    /// 键到工单列表。
    /// </returns>
    private static Dictionary<string, List<TaktPpSapOrders>> GroupOrders(List<TaktPpSapOrders> rows)
    {
        var byKey = new Dictionary<string, List<TaktPpSapOrders>>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var key = OrderKey(row.D_SAP_COOIS_C002, row.D_SAP_COOIS_C003);
            if (!byKey.TryGetValue(key, out var list))
            {
                list = [];
                byKey[key] = list;
            }

            list.Add(row);
        }

        return byKey;
    }

    /// <summary>
    /// 按物料号分组已有物料。
    /// </summary>
    /// <param name="rows">
    /// 目标库物料。
    /// </param>
    /// <returns>
    /// 物料号到物料列表。
    /// </returns>
    private static Dictionary<string, List<TaktPpSapMaterial>> GroupMaterials(List<TaktPpSapMaterial> rows)
    {
        var byMaterial = new Dictionary<string, List<TaktPpSapMaterial>>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var key = row.D_SAP_ZCA1D_Z002 ?? string.Empty;
            if (!byMaterial.TryGetValue(key, out var list))
            {
                list = [];
                byMaterial[key] = list;
            }

            list.Add(row);
        }

        return byMaterial;
    }

    private static void ApplyMaterial(TaktPpSapMaterial target, TaktPpSapMaterial source)
    {
        target.D_SAP_ZCA1D_Z001 = source.D_SAP_ZCA1D_Z001;
        target.D_SAP_ZCA1D_Z002 = source.D_SAP_ZCA1D_Z002;
        target.D_SAP_ZCA1D_Z003 = source.D_SAP_ZCA1D_Z003;
        target.D_SAP_ZCA1D_Z004 = source.D_SAP_ZCA1D_Z004;
        target.D_SAP_ZCA1D_Z005 = source.D_SAP_ZCA1D_Z005;
        target.D_SAP_ZCA1D_Z006 = source.D_SAP_ZCA1D_Z006;
        target.D_SAP_ZCA1D_Z007 = source.D_SAP_ZCA1D_Z007;
        target.D_SAP_ZCA1D_Z008 = source.D_SAP_ZCA1D_Z008;
        target.D_SAP_ZCA1D_Z009 = source.D_SAP_ZCA1D_Z009;
        target.D_SAP_ZCA1D_Z010 = source.D_SAP_ZCA1D_Z010;
        target.D_SAP_ZCA1D_Z011 = source.D_SAP_ZCA1D_Z011;
        target.D_SAP_ZCA1D_Z012 = source.D_SAP_ZCA1D_Z012;
        target.D_SAP_ZCA1D_Z013 = source.D_SAP_ZCA1D_Z013;
        target.D_SAP_ZCA1D_Z014 = source.D_SAP_ZCA1D_Z014;
        target.D_SAP_ZCA1D_Z015 = source.D_SAP_ZCA1D_Z015;
        target.D_SAP_ZCA1D_Z016 = source.D_SAP_ZCA1D_Z016;
        target.D_SAP_ZCA1D_Z017 = source.D_SAP_ZCA1D_Z017;
        target.D_SAP_ZCA1D_Z018 = source.D_SAP_ZCA1D_Z018;
        target.D_SAP_ZCA1D_Z019 = source.D_SAP_ZCA1D_Z019;
        target.D_SAP_ZCA1D_Z020 = source.D_SAP_ZCA1D_Z020;
        target.D_SAP_ZCA1D_Z021 = source.D_SAP_ZCA1D_Z021;
        target.D_SAP_ZCA1D_Z022 = source.D_SAP_ZCA1D_Z022;
        target.D_SAP_ZCA1D_Z023 = source.D_SAP_ZCA1D_Z023;
        target.D_SAP_ZCA1D_Z024 = source.D_SAP_ZCA1D_Z024;
        target.D_SAP_ZCA1D_Z025 = source.D_SAP_ZCA1D_Z025;
        target.D_SAP_ZCA1D_Z026 = source.D_SAP_ZCA1D_Z026;
        target.D_SAP_ZCA1D_Z027 = source.D_SAP_ZCA1D_Z027;
        target.D_SAP_ZCA1D_Z028 = source.D_SAP_ZCA1D_Z028;
        target.D_SAP_ZCA1D_Z029 = source.D_SAP_ZCA1D_Z029;
        target.D_SAP_ZCA1D_Z030 = source.D_SAP_ZCA1D_Z030;
        target.D_SAP_ZCA1D_Z031 = source.D_SAP_ZCA1D_Z031;
        target.D_SAP_ZCA1D_Z032 = source.D_SAP_ZCA1D_Z032;
        target.D_SAP_ZCA1D_Z033 = source.D_SAP_ZCA1D_Z033;
        target.D_SAP_ZCA1D_Z034 = source.D_SAP_ZCA1D_Z034;
    }

    private static TaktPpSapMaterial MapMaterial(DataRow row)
        => new()
        {
            D_SAP_ZCA1D_Z001 = Fit(CellText(row[1]), 4),
            D_SAP_ZCA1D_Z002 = Fit(CellText(row[2]), 20),
            D_SAP_ZCA1D_Z003 = Fit(CellText(row[3]), 1),
            D_SAP_ZCA1D_Z004 = Fit(CellText(row[4]), 4),
            D_SAP_ZCA1D_Z005 = Fit(CellText(row[5]), 40),
            D_SAP_ZCA1D_Z006 = Fit(CellText(row[6]), 4),
            D_SAP_ZCA1D_Z007 = Fit(CellText(row[7]), 40),
            D_SAP_ZCA1D_Z008 = Fit(CellText(row[8]), 10),
            D_SAP_ZCA1D_Z009 = Fit(CellText(row[9]), 4),
            D_SAP_ZCA1D_Z010 = Fit(CellText(row[10]), 1),
            D_SAP_ZCA1D_Z011 = Fit(CellText(row[11]), 2),
            D_SAP_ZCA1D_Z012 = Fit(CellText(row[12]), 1),
            D_SAP_ZCA1D_Z013 = CellInt(row[13]),
            D_SAP_ZCA1D_Z014 = Fit(CellText(row[14]), 4),
            D_SAP_ZCA1D_Z015 = CellInt(row[15]),
            D_SAP_ZCA1D_Z016 = Fit(CellText(row[16]), 4),
            D_SAP_ZCA1D_Z017 = Fit(CellText(row[17]), 8),
            D_SAP_ZCA1D_Z018 = CellDecimal(row[18]),
            D_SAP_ZCA1D_Z019 = Fit(CellText(row[19]), 1),
            D_SAP_ZCA1D_Z020 = Fit(CellText(row[20]), 5),
            D_SAP_ZCA1D_Z021 = Fit(CellText(row[21]), 10),
            D_SAP_ZCA1D_Z022 = Fit(CellText(row[22]), 1),
            D_SAP_ZCA1D_Z023 = Fit(CellText(row[23]), 40),
            D_SAP_ZCA1D_Z024 = Fit(CellText(row[24]), 40),
            D_SAP_ZCA1D_Z025 = Fit(CellText(row[25]), 4),
            D_SAP_ZCA1D_Z026 = CellDecimal(row[26]),
            D_SAP_ZCA1D_Z027 = Fit(CellText(row[27]), 4),
            D_SAP_ZCA1D_Z028 = Fit(CellText(row[28]), 1),
            D_SAP_ZCA1D_Z029 = Fit(CellText(row[29]), 4),
            D_SAP_ZCA1D_Z030 = Fit(CellText(row[30]), 4),
            D_SAP_ZCA1D_Z031 = Fit(CellText(row[31]), 4),
            D_SAP_ZCA1D_Z032 = Fit(CellText(row[32]), 40),
            D_SAP_ZCA1D_Z033 = CellDecimal(row[33]),
            D_SAP_ZCA1D_Z034 = Fit(CellText(row[34]), 2)
        };

    private static string OrderKey(string orderNo, string material)
        => orderNo + "\u001f" + material;

    private static void StampNewOrder(TaktPpSapOrders row, DateTime now, string op)
    {
        row.Guid = Guid.NewGuid();
        row.IsDelete = 0;
        row.Creator = op;
        row.CreateTime = now;
        row.Modifier = null;
        row.ModifyTime = null;
    }

    private static void StampNewMaterial(TaktPpSapMaterial row, DateTime now, string op)
    {
        row.Guid = Guid.NewGuid();
        row.IsDelete = 0;
        row.Creator = op;
        row.CreateTime = now;
        row.Modifier = null;
        row.ModifyTime = null;
    }
}
