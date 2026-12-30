// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktPpSapEcnService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SAP 主设变表（同步映射实体） 服务实现。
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
/// SAP 主设变表（同步映射实体） 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktPpSapEcnDtos。
/// </remarks>
public sealed class TaktPpSapEcnService : ITaktPpSapEcnService
{
    private readonly ITaktRepository<TaktPpSapEcn> _ppSapEcnRepository;

    /// <summary>
    /// 构造SAP 主设变表（同步映射实体） 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktPpSapEcnService(ITaktRepository<TaktPpSapEcn> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _ppSapEcnRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询SAP 主设变表（同步映射实体）。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktPpSapEcnDto>> GetPpSapEcnListAsync(TaktPpSapEcnQueryDto? query)
    {
        query ??= new TaktPpSapEcnQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _ppSapEcnRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktPpSapEcnDto>
        {
            Items = data.Adapt<List<TaktPpSapEcnDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条SAP 主设变表（同步映射实体）。
    /// </summary>
    /// <param name="guid">
    /// 主键 Guid。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktPpSapEcnDto?> GetPpSapEcnByIdAsync(Guid guid)
    {
        var entity = await _ppSapEcnRepository.GetByIdAsync(guid).ConfigureAwait(false);
        return entity?.Adapt<TaktPpSapEcnDto>();
    }

    /// <summary>
    /// 新增SAP 主设变表（同步映射实体）。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktPpSapEcnDto> CreatePpSapEcnAsync(TaktPpSapEcnCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktPpSapEcn>();
        entity = await _ppSapEcnRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktPpSapEcnDto>();
    }

    /// <summary>
    /// 更新SAP 主设变表（同步映射实体）。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktPpSapEcnDto> UpdatePpSapEcnAsync(TaktPpSapEcnUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _ppSapEcnRepository.GetByIdAsync(dto.Guid).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        dto.Adapt(entity);
        await _ppSapEcnRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktPpSapEcnDto>();
    }

    /// <summary>
    /// 删除SAP 主设变表（同步映射实体）。
    /// </summary>
    /// <param name="guid">
    /// 主键 Guid。
    /// </param>
    public async Task DeletePpSapEcnAsync(Guid guid)
    {
        await _ppSapEcnRepository.DeleteAsync(guid).ConfigureAwait(false);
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
    public Task<(string fileName, byte[] content)> GetPpSapEcnTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktPpSapEcnImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportPpSapEcnAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktPpSapEcnImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _ppSapEcnRepository.CreateAsync(row.Adapt<TaktPpSapEcn>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportPpSapEcnAsync(TaktPpSapEcnQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _ppSapEcnRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktPpSapEcnExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktPpSapEcn, bool>> QueryExpression(TaktPpSapEcnQueryDto? queryDto)
    {
        queryDto ??= new TaktPpSapEcnQueryDto();
        var exp = Expressionable.Create<TaktPpSapEcn>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.D_SAP_ZPABD_Z001 != null && x.D_SAP_ZPABD_Z001.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z002 != null && x.D_SAP_ZPABD_Z002.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z003 != null && x.D_SAP_ZPABD_Z003.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z004 != null && x.D_SAP_ZPABD_Z004.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z005 != null && x.D_SAP_ZPABD_Z005.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z006 != null && x.D_SAP_ZPABD_Z006.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z007 != null && x.D_SAP_ZPABD_Z007.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z008 != null && x.D_SAP_ZPABD_Z008.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z009 != null && x.D_SAP_ZPABD_Z009.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z010 != null && x.D_SAP_ZPABD_Z010.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z011 != null && x.D_SAP_ZPABD_Z011.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z012 != null && x.D_SAP_ZPABD_Z012.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z013 != null && x.D_SAP_ZPABD_Z013.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z014 != null && x.D_SAP_ZPABD_Z014.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z015 != null && x.D_SAP_ZPABD_Z015.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z016 != null && x.D_SAP_ZPABD_Z016.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z017 != null && x.D_SAP_ZPABD_Z017.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z018 != null && x.D_SAP_ZPABD_Z018.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z019 != null && x.D_SAP_ZPABD_Z019.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z020 != null && x.D_SAP_ZPABD_Z020.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z021 != null && x.D_SAP_ZPABD_Z021.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z022 != null && x.D_SAP_ZPABD_Z022.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z023 != null && x.D_SAP_ZPABD_Z023.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z024 != null && x.D_SAP_ZPABD_Z024.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z025 != null && x.D_SAP_ZPABD_Z025.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z026 != null && x.D_SAP_ZPABD_Z026.Contains(keyword)) ||
                (x.D_SAP_ZPABD_Z027 != null && x.D_SAP_ZPABD_Z027.Contains(keyword)) ||
                (x.Remark != null && x.Remark.Contains(keyword)) ||
                (x.Creator != null && x.Creator.Contains(keyword)) ||
                (x.Modifier != null && x.Modifier.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z001))
            exp = exp.And(x => x.D_SAP_ZPABD_Z001 != null && x.D_SAP_ZPABD_Z001.Contains(queryDto.D_SAP_ZPABD_Z001.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z002))
            exp = exp.And(x => x.D_SAP_ZPABD_Z002 != null && x.D_SAP_ZPABD_Z002.Contains(queryDto.D_SAP_ZPABD_Z002.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z003))
            exp = exp.And(x => x.D_SAP_ZPABD_Z003 != null && x.D_SAP_ZPABD_Z003.Contains(queryDto.D_SAP_ZPABD_Z003.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z004))
            exp = exp.And(x => x.D_SAP_ZPABD_Z004 != null && x.D_SAP_ZPABD_Z004.Contains(queryDto.D_SAP_ZPABD_Z004.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z005Start))
            exp = exp.And(x => x.D_SAP_ZPABD_Z005 != null && string.Compare(x.D_SAP_ZPABD_Z005, queryDto.D_SAP_ZPABD_Z005Start.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z005End))
            exp = exp.And(x => x.D_SAP_ZPABD_Z005 != null && string.Compare(x.D_SAP_ZPABD_Z005, queryDto.D_SAP_ZPABD_Z005End.Trim()) <= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z006))
            exp = exp.And(x => x.D_SAP_ZPABD_Z006 != null && x.D_SAP_ZPABD_Z006.Contains(queryDto.D_SAP_ZPABD_Z006.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z007))
            exp = exp.And(x => x.D_SAP_ZPABD_Z007 != null && x.D_SAP_ZPABD_Z007.Contains(queryDto.D_SAP_ZPABD_Z007.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z008))
            exp = exp.And(x => x.D_SAP_ZPABD_Z008 != null && x.D_SAP_ZPABD_Z008.Contains(queryDto.D_SAP_ZPABD_Z008.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z009))
            exp = exp.And(x => x.D_SAP_ZPABD_Z009 != null && x.D_SAP_ZPABD_Z009.Contains(queryDto.D_SAP_ZPABD_Z009.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z010))
            exp = exp.And(x => x.D_SAP_ZPABD_Z010 != null && x.D_SAP_ZPABD_Z010.Contains(queryDto.D_SAP_ZPABD_Z010.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z011))
            exp = exp.And(x => x.D_SAP_ZPABD_Z011 != null && x.D_SAP_ZPABD_Z011.Contains(queryDto.D_SAP_ZPABD_Z011.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z012))
            exp = exp.And(x => x.D_SAP_ZPABD_Z012 != null && x.D_SAP_ZPABD_Z012.Contains(queryDto.D_SAP_ZPABD_Z012.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z013))
            exp = exp.And(x => x.D_SAP_ZPABD_Z013 != null && x.D_SAP_ZPABD_Z013.Contains(queryDto.D_SAP_ZPABD_Z013.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z014))
            exp = exp.And(x => x.D_SAP_ZPABD_Z014 != null && x.D_SAP_ZPABD_Z014.Contains(queryDto.D_SAP_ZPABD_Z014.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z015))
            exp = exp.And(x => x.D_SAP_ZPABD_Z015 != null && x.D_SAP_ZPABD_Z015.Contains(queryDto.D_SAP_ZPABD_Z015.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z016))
            exp = exp.And(x => x.D_SAP_ZPABD_Z016 != null && x.D_SAP_ZPABD_Z016.Contains(queryDto.D_SAP_ZPABD_Z016.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z017))
            exp = exp.And(x => x.D_SAP_ZPABD_Z017 != null && x.D_SAP_ZPABD_Z017.Contains(queryDto.D_SAP_ZPABD_Z017.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z018))
            exp = exp.And(x => x.D_SAP_ZPABD_Z018 != null && x.D_SAP_ZPABD_Z018.Contains(queryDto.D_SAP_ZPABD_Z018.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z019))
            exp = exp.And(x => x.D_SAP_ZPABD_Z019 != null && x.D_SAP_ZPABD_Z019.Contains(queryDto.D_SAP_ZPABD_Z019.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z020))
            exp = exp.And(x => x.D_SAP_ZPABD_Z020 != null && x.D_SAP_ZPABD_Z020.Contains(queryDto.D_SAP_ZPABD_Z020.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z021))
            exp = exp.And(x => x.D_SAP_ZPABD_Z021 != null && x.D_SAP_ZPABD_Z021.Contains(queryDto.D_SAP_ZPABD_Z021.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z022))
            exp = exp.And(x => x.D_SAP_ZPABD_Z022 != null && x.D_SAP_ZPABD_Z022.Contains(queryDto.D_SAP_ZPABD_Z022.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z023))
            exp = exp.And(x => x.D_SAP_ZPABD_Z023 != null && x.D_SAP_ZPABD_Z023.Contains(queryDto.D_SAP_ZPABD_Z023.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z024))
            exp = exp.And(x => x.D_SAP_ZPABD_Z024 != null && x.D_SAP_ZPABD_Z024.Contains(queryDto.D_SAP_ZPABD_Z024.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z025))
            exp = exp.And(x => x.D_SAP_ZPABD_Z025 != null && x.D_SAP_ZPABD_Z025.Contains(queryDto.D_SAP_ZPABD_Z025.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z026))
            exp = exp.And(x => x.D_SAP_ZPABD_Z026 != null && x.D_SAP_ZPABD_Z026.Contains(queryDto.D_SAP_ZPABD_Z026.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.D_SAP_ZPABD_Z027))
            exp = exp.And(x => x.D_SAP_ZPABD_Z027 != null && x.D_SAP_ZPABD_Z027.Contains(queryDto.D_SAP_ZPABD_Z027.Trim()));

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