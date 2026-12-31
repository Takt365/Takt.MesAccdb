// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapEcnSubValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapEcnSub 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapEcnSub验证器。
/// </summary>
public sealed class TaktPpSapEcnSubCreateValidator : AbstractValidator<TaktPpSapEcnSubCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapEcnSubCreateValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_S001)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S002)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainmaterialcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S003)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.upperlevelcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S004)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldmaterialscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S005)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.olddescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S007)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S008)
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newmaterialcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S009)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newdescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S011)
            .MaximumLength(120).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S012)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S013)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S014)
            .MaximumLength(4).WithMessage("ui.text.n410.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S015)
            .MaximumLength(4).WithMessage("ui.text.n413.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.instructionscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S016)
            .MaximumLength(4).WithMessage("ui.text.n47.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S017)
            .MaximumLength(8).WithMessage("ui.text.bomyyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomeffectivedateyyyymmddcontainsspec.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapEcnSub验证器。
/// </summary>
public sealed class TaktPpSapEcnSubUpdateValidator : AbstractValidator<TaktPpSapEcnSubUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapEcnSubUpdateValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_S001)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S002)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainmaterialcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S003)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.upperlevelcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S004)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldmaterialscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S005)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.olddescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S007)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S008)
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newmaterialcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S009)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newdescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S011)
            .MaximumLength(120).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S012)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S013)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S014)
            .MaximumLength(4).WithMessage("ui.text.n410.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S015)
            .MaximumLength(4).WithMessage("ui.text.n413.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.instructionscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S016)
            .MaximumLength(4).WithMessage("ui.text.n47.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S017)
            .MaximumLength(8).WithMessage("ui.text.bomyyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomeffectivedateyyyymmddcontainsspec.invalid");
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
/// 导入TaktPpSapEcnSub验证器。
/// </summary>
public sealed class TaktPpSapEcnSubImportValidator : AbstractValidator<TaktPpSapEcnSubImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapEcnSubImportValidator()
    {
        RuleFor(x => x.D_SAP_ZPABD_S001)
            .NotEmpty().WithMessage("ui.text.ecnnumbercannotbeempty.required")
            .MaximumLength(6).WithMessage("ui.text.n6.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ecnnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S002)
            .MaximumLength(20).WithMessage("ui.text.n2012.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.mainmaterialcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S003)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.upperlevelcontainsspecialcharactersp.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S004)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldmaterialscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S005)
            .MaximumLength(40).WithMessage("ui.text.n4013.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.olddescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S007)
            .MaximumLength(120).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.oldlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S008)
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newmaterialcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S009)
            .MaximumLength(40).WithMessage("ui.text.n4020.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newdescriptioncontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S011)
            .MaximumLength(120).WithMessage("ui.text.n1202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.newlocationcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S012)
            .MaximumLength(4).WithMessage("ui.text.bom4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomnumbercontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S013)
            .MaximumLength(4).WithMessage("ui.text.n44.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.interchangeabilitycontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S014)
            .MaximumLength(4).WithMessage("ui.text.n410.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.distinguishcontainsspecialcharacters.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S015)
            .MaximumLength(4).WithMessage("ui.text.n413.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.instructionscontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S016)
            .MaximumLength(4).WithMessage("ui.text.n47.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.disposalofoldpartscontainsspecialcha.invalid");
        RuleFor(x => x.D_SAP_ZPABD_S017)
            .MaximumLength(8).WithMessage("ui.text.bomyyyymmdd8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bomeffectivedateyyyymmddcontainsspec.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
