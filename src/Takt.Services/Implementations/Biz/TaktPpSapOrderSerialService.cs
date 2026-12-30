// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktPpSapOrderSerialService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 工单序列号 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// SAP 工单序列号 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktPpSapOrderSerialDtos。
/// </remarks>
public sealed class TaktPpSapOrderSerialService : ITaktPpSapOrderSerialService
{
    private readonly ITaktRepository<TaktPpSapOrderSerial> _ppSapOrderSerialRepository;

    /// <summary>
    /// 构造SAP 工单序列号 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktPpSapOrderSerialService(ITaktRepository<TaktPpSapOrderSerial> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _ppSapOrderSerialRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询SAP 工单序列号。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktPpSapOrderSerialDto>> GetPpSapOrderSerialListAsync(TaktPpSapOrderSerialQueryDto? query)
    {
        query ??= new TaktPpSapOrderSerialQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _ppSapOrderSerialRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktPpSapOrderSerialDto>
        {
            Items = data.Adapt<List<TaktPpSapOrderSerialDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条SAP 工单序列号。
    /// </summary>
    /// <param name="guid">
    /// 主键 Guid。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktPpSapOrderSerialDto?> GetPpSapOrderSerialByIdAsync(Guid guid)
    {
        var entity = await _ppSapOrderSerialRepository.GetByIdAsync(guid).ConfigureAwait(false);
        return entity?.Adapt<TaktPpSapOrderSerialDto>();
    }

    /// <summary>
    /// 新增SAP 工单序列号。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktPpSapOrderSerialDto> CreatePpSapOrderSerialAsync(TaktPpSapOrderSerialCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktPpSapOrderSerial>();
        entity = await _ppSapOrderSerialRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktPpSapOrderSerialDto>();
    }

    /// <summary>
    /// 更新SAP 工单序列号。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktPpSapOrderSerialDto> UpdatePpSapOrderSerialAsync(TaktPpSapOrderSerialUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _ppSapOrderSerialRepository.GetByIdAsync(dto.Guid).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        dto.Adapt(entity);
        await _ppSapOrderSerialRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktPpSapOrderSerialDto>();
    }

    /// <summary>
    /// 删除SAP 工单序列号。
    /// </summary>
    /// <param name="guid">
    /// 主键 Guid。
    /// </param>
    public async Task DeletePpSapOrderSerialAsync(Guid guid)
    {
        await _ppSapOrderSerialRepository.DeleteAsync(guid).ConfigureAwait(false);
    }

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] content)> GetPpSapOrderSerialTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktPpSapOrderSerialImportDto), sheetName, fileName));

    /// <summary>
    /// 从 Excel 导入。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public Task<(int success, int fail, List<string> errors)> ImportPpSapOrderSerialAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktPpSapOrderSerialImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _ppSapOrderSerialRepository.CreateAsync(row.Adapt<TaktPpSapOrderSerial>()).GetAwaiter().GetResult()));

    /// <summary>
    /// 导出 Excel。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPpSapOrderSerialAsync(TaktPpSapOrderSerialQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _ppSapOrderSerialRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktPpSapOrderSerialExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配字符串字段。日期条件使用 Start、End 后缀。未指定删除标记时排除已删除行。
    /// </remarks>
    private static Expression<Func<TaktPpSapOrderSerial, bool>> QueryExpression(TaktPpSapOrderSerialQueryDto? queryDto)
    {
        queryDto ??= new TaktPpSapOrderSerialQueryDto();
        var exp = Expressionable.Create<TaktPpSapOrderSerial>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.D_SAP_SER05_C001 != null && x.D_SAP_SER05_C001.Contains(keyword)) ||
                (x.D_SAP_SER05_C002 != null && x.D_SAP_SER05_C002.Contains(keyword)) ||
                (x.D_SAP_SER05_C003 != null && x.D_SAP_SER05_C003.Contains(keyword)) ||
                (x.D_SAP_SER05_C004 != null && x.D_SAP_SER05_C004.Contains(keyword)) ||
                (x.Remark != null && x.Remark.Contains(keyword)) ||
                (x.Creator != null && x.Creator.Contains(keyword)) ||
                (x.Modifier != null && x.Modifier.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_SER05_C001))
            exp = exp.And(x => x.D_SAP_SER05_C001 != null && x.D_SAP_SER05_C001.Contains(queryDto.D_SAP_SER05_C001.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_SER05_C002))
            exp = exp.And(x => x.D_SAP_SER05_C002 != null && x.D_SAP_SER05_C002.Contains(queryDto.D_SAP_SER05_C002.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_SER05_C003))
            exp = exp.And(x => x.D_SAP_SER05_C003 != null && x.D_SAP_SER05_C003.Contains(queryDto.D_SAP_SER05_C003.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_SER05_C004))
            exp = exp.And(x => x.D_SAP_SER05_C004 != null && x.D_SAP_SER05_C004.Contains(queryDto.D_SAP_SER05_C004.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        if (queryDto.IsDelete is not null)
            exp = exp.And(x => x.IsDelete == queryDto.IsDelete.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.Creator))
            exp = exp.And(x => x.Creator != null && x.Creator.Contains(queryDto.Creator.Trim()));

        if (queryDto.CreateTimeStart is not null)
            exp = exp.And(x => x.CreateTime >= queryDto.CreateTimeStart.Value);

        if (queryDto.CreateTimeEnd is not null)
        {
            var createTimeEnd = queryDto.CreateTimeEnd.Value;
            if (createTimeEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createTimeNext = createTimeEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreateTime < createTimeNext);
            }
            else
            {
                exp = exp.And(x => x.CreateTime <= createTimeEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Modifier))
            exp = exp.And(x => x.Modifier != null && x.Modifier.Contains(queryDto.Modifier.Trim()));

        if (queryDto.ModifyTimeStart is not null)
            exp = exp.And(x => x.ModifyTime >= queryDto.ModifyTimeStart.Value);

        if (queryDto.ModifyTimeEnd is not null)
        {
            var modifyTimeEnd = queryDto.ModifyTimeEnd.Value;
            if (modifyTimeEnd.TimeOfDay == TimeSpan.Zero)
            {
                var modifyTimeNext = modifyTimeEnd.Date.AddDays(1);
                exp = exp.And(x => x.ModifyTime < modifyTimeNext);
            }
            else
            {
                exp = exp.And(x => x.ModifyTime <= modifyTimeEnd);
            }
        }

        return exp.ToExpression();
    }
}