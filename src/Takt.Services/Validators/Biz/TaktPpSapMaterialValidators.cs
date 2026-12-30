// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktPpSapMaterialValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktPpSapMaterial 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktPpSapMaterial验证器。
/// </summary>
public sealed class TaktPpSapMaterialCreateValidator : AbstractValidator<TaktPpSapMaterialCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktPpSapMaterialCreateValidator()
    {
        RuleFor(x => x.D_SAP_ZCA1D_Z001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z002)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z003)
            .MaximumLength(1).WithMessage("ui.text.n16.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.industryareascontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z004)
            .MaximumLength(4).WithMessage("ui.text.n412.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialtypecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z005)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z006)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z007)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.classcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z008)
            .MaximumLength(10).WithMessage("ui.text.n107.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialgroupcontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z009)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.purchasinggroupcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z010)
            .MaximumLength(1).WithMessage("ui.text.n1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.procurementtypecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z011)
            .MaximumLength(2).WithMessage("ui.text.n22.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.specialpurchasecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z012)
            .MaximumLength(1).WithMessage("ui.text.n15.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bulkmaterialscontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z014)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z016)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z017)
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.planneddeliverydayscontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z019)
            .MaximumLength(1).WithMessage("ui.text.n13.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inspectiontostockcontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z020)
            .MaximumLength(5).WithMessage("ui.text.n52.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.profitcentercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z021)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.differencecodecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z022)
            .MaximumLength(1).WithMessage("ui.text.n14.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchmanagementcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z023)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturermaterialcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z024)
            .MaximumLength(40).WithMessage("ui.text.n4025.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z025)
            .MaximumLength(4).WithMessage("ui.text.n49.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.evaluationclasscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z027)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z028)
            .MaximumLength(1).WithMessage("ui.text.n12.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.pricecontrolcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z029)
            .MaximumLength(4).WithMessage("ui.text.n46.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.priceunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z030)
            .MaximumLength(4).WithMessage("ui.text.n48.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.internalproductionandwarehousingcont.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z031)
            .MaximumLength(4).WithMessage("ui.text.n411.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.externalprocurementwarehousingcontai.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z032)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inventorypositioncontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z034)
            .MaximumLength(2).WithMessage("ui.text.n2.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.crossplantmaterialstatuscontainsspec.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}

/// <summary>
/// 更新TaktPpSapMaterial验证器。
/// </summary>
public sealed class TaktPpSapMaterialUpdateValidator : AbstractValidator<TaktPpSapMaterialUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktPpSapMaterialUpdateValidator()
    {
        RuleFor(x => x.D_SAP_ZCA1D_Z001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z002)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z003)
            .MaximumLength(1).WithMessage("ui.text.n16.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.industryareascontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z004)
            .MaximumLength(4).WithMessage("ui.text.n412.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialtypecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z005)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z006)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z007)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.classcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z008)
            .MaximumLength(10).WithMessage("ui.text.n107.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialgroupcontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z009)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.purchasinggroupcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z010)
            .MaximumLength(1).WithMessage("ui.text.n1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.procurementtypecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z011)
            .MaximumLength(2).WithMessage("ui.text.n22.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.specialpurchasecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z012)
            .MaximumLength(1).WithMessage("ui.text.n15.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bulkmaterialscontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z014)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z016)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z017)
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.planneddeliverydayscontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z019)
            .MaximumLength(1).WithMessage("ui.text.n13.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inspectiontostockcontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z020)
            .MaximumLength(5).WithMessage("ui.text.n52.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.profitcentercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z021)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.differencecodecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z022)
            .MaximumLength(1).WithMessage("ui.text.n14.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchmanagementcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z023)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturermaterialcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z024)
            .MaximumLength(40).WithMessage("ui.text.n4025.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z025)
            .MaximumLength(4).WithMessage("ui.text.n49.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.evaluationclasscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z027)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z028)
            .MaximumLength(1).WithMessage("ui.text.n12.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.pricecontrolcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z029)
            .MaximumLength(4).WithMessage("ui.text.n46.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.priceunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z030)
            .MaximumLength(4).WithMessage("ui.text.n48.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.internalproductionandwarehousingcont.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z031)
            .MaximumLength(4).WithMessage("ui.text.n411.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.externalprocurementwarehousingcontai.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z032)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inventorypositioncontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z034)
            .MaximumLength(2).WithMessage("ui.text.n2.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.crossplantmaterialstatuscontainsspec.invalid");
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
/// 导入TaktPpSapMaterial验证器。
/// </summary>
public sealed class TaktPpSapMaterialImportValidator : AbstractValidator<TaktPpSapMaterialImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktPpSapMaterialImportValidator()
    {
        RuleFor(x => x.D_SAP_ZCA1D_Z001)
            .MaximumLength(4).WithMessage("ui.text.n43.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.factorycontainsspecialcharactersplea.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z002)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z003)
            .MaximumLength(1).WithMessage("ui.text.n16.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.industryareascontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z004)
            .MaximumLength(4).WithMessage("ui.text.n412.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialtypecontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z005)
            .MaximumLength(40).WithMessage("ui.text.n4019.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z006)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z007)
            .MaximumLength(40).WithMessage("ui.text.n4011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.classcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z008)
            .MaximumLength(10).WithMessage("ui.text.n107.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialgroupcontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z009)
            .MaximumLength(4).WithMessage("ui.text.n42.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.purchasinggroupcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z010)
            .MaximumLength(1).WithMessage("ui.text.n1.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.procurementtypecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z011)
            .MaximumLength(2).WithMessage("ui.text.n22.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.specialpurchasecontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z012)
            .MaximumLength(1).WithMessage("ui.text.n15.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.bulkmaterialscontainsspecialcharacte.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z014)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z016)
            .MaximumLength(4).WithMessage("ui.text.n45.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.basicunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z017)
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.planneddeliverydayscontainsspecialch.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z019)
            .MaximumLength(1).WithMessage("ui.text.n13.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inspectiontostockcontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z020)
            .MaximumLength(5).WithMessage("ui.text.n52.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.profitcentercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z021)
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.differencecodecontainsspecialcharact.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z022)
            .MaximumLength(1).WithMessage("ui.text.n14.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.batchmanagementcontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z023)
            .MaximumLength(40).WithMessage("ui.text.n4024.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturermaterialcontainsspecialc.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z024)
            .MaximumLength(40).WithMessage("ui.text.n4025.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.manufacturercontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z025)
            .MaximumLength(4).WithMessage("ui.text.n49.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.evaluationclasscontainsspecialcharac.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z027)
            .MaximumLength(4).WithMessage("ui.text.n4.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycontainsspecialcharactersple.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z028)
            .MaximumLength(1).WithMessage("ui.text.n12.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.pricecontrolcontainsspecialcharacter.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z029)
            .MaximumLength(4).WithMessage("ui.text.n46.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.priceunitcontainsspecialcharacterspl.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z030)
            .MaximumLength(4).WithMessage("ui.text.n48.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.internalproductionandwarehousingcont.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z031)
            .MaximumLength(4).WithMessage("ui.text.n411.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.externalprocurementwarehousingcontai.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z032)
            .MaximumLength(40).WithMessage("ui.text.n4015.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.inventorypositioncontainsspecialchar.invalid");
        RuleFor(x => x.D_SAP_ZCA1D_Z034)
            .MaximumLength(2).WithMessage("ui.text.n2.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.crossplantmaterialstatuscontainsspec.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkscontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Creator)
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.createdbycontainsspecialcharactersplease.invalid");
    }
}
