// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapManhourValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapManhour 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapManhour验证器。
/// </summary>
public sealed class TaktPpSapManhourCreateValidator : AbstractValidator<TaktPpSapManhourCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapManhourCreateValidator()
    {
        RuleFor(x => x.D_SAP_ZPBLD_Z001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z002)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z003)
            .MaximumLength(10).WithMessage("ui.text.n103.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workcentercontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4026.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.centertextcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z006)
            .MaximumLength(1).WithMessage("ui.text.a1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitacontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z008)
            .MaximumLength(3).WithMessage("ui.text.b3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitbcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapManhour验证器。
/// </summary>
public sealed class TaktPpSapManhourUpdateValidator : AbstractValidator<TaktPpSapManhourUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapManhourUpdateValidator()
    {
        RuleFor(x => x.D_SAP_ZPBLD_Z001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z002)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z003)
            .MaximumLength(10).WithMessage("ui.text.n103.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workcentercontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4026.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.centertextcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z006)
            .MaximumLength(1).WithMessage("ui.text.a1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitacontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z008)
            .MaximumLength(3).WithMessage("ui.text.b3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitbcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
        RuleFor(x => x.Guid)
            .NotEmpty().WithMessage("ui.text.guid.message");
    }
}

/// <summary>
/// 导入TaktPpSapManhour验证器。
/// </summary>
public sealed class TaktPpSapManhourImportValidator : AbstractValidator<TaktPpSapManhourImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapManhourImportValidator()
    {
        RuleFor(x => x.D_SAP_ZPBLD_Z001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z002)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z003)
            .MaximumLength(10).WithMessage("ui.text.n103.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workcentercontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z004)
            .MaximumLength(40).WithMessage("ui.text.n4026.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.centertextcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z006)
            .MaximumLength(1).WithMessage("ui.text.a1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitacontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZPBLD_Z008)
            .MaximumLength(3).WithMessage("ui.text.b3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.unitbcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
