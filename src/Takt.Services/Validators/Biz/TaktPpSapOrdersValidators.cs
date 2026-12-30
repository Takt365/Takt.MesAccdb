// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapOrdersValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapOrders 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapOrders验证器。
/// </summary>
public sealed class TaktPpSapOrdersCreateValidator : AbstractValidator<TaktPpSapOrdersCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapOrdersCreateValidator()
    {
        RuleFor(x => x.D_SAP_COOIS_C001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_COOIS_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_COOIS_C003)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C004)
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_COOIS_C007)
            .MaximumLength(8).WithMessage("ui.text.n82.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.datecontainsspecialcharacterspleaser.invalid");
        RuleFor(x => x.D_SAP_COOIS_C008)
            .MaximumLength(10).WithMessage("ui.text.n106.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.goodluckcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C009)
            .MaximumLength(5).WithMessage("ui.text.n5.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.categorycontainsspecialcharactersple.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapOrders验证器。
/// </summary>
public sealed class TaktPpSapOrdersUpdateValidator : AbstractValidator<TaktPpSapOrdersUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapOrdersUpdateValidator()
    {
        RuleFor(x => x.D_SAP_COOIS_C001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_COOIS_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_COOIS_C003)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C004)
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_COOIS_C007)
            .MaximumLength(8).WithMessage("ui.text.n82.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.datecontainsspecialcharacterspleaser.invalid");
        RuleFor(x => x.D_SAP_COOIS_C008)
            .MaximumLength(10).WithMessage("ui.text.n106.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.goodluckcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C009)
            .MaximumLength(5).WithMessage("ui.text.n5.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.categorycontainsspecialcharactersple.invalid");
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
/// 导入TaktPpSapOrders验证器。
/// </summary>
public sealed class TaktPpSapOrdersImportValidator : AbstractValidator<TaktPpSapOrdersImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapOrdersImportValidator()
    {
        RuleFor(x => x.D_SAP_COOIS_C001)
            .NotEmpty().WithMessage("ui.text.plantcannotbeempty.required")
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_COOIS_C002)
            .NotEmpty().WithMessage("ui.text.workordercannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.workordercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_COOIS_C003)
            .NotEmpty().WithMessage("ui.text.materialcannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C004)
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_COOIS_C007)
            .MaximumLength(8).WithMessage("ui.text.n82.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.datecontainsspecialcharacterspleaser.invalid");
        RuleFor(x => x.D_SAP_COOIS_C008)
            .MaximumLength(10).WithMessage("ui.text.n106.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.goodluckcontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_COOIS_C009)
            .MaximumLength(5).WithMessage("ui.text.n5.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.categorycontainsspecialcharactersple.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
