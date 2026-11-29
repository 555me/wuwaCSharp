using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class WheelTowerRecordRoleGridItem : LoopScrollMediumItemGrid<RoleDataWithBranch>
{
	protected override void OnStart()
	{
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		SetToggleInteractive(state: false);
	}

	protected override void OnRefresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		int num = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
		if (roleDataById == null)
		{
			return;
		}
		int roleEnergy = WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(roleId);
		int roleCost = WheelTowerModel.Instance.GetRoleCost(roleId);
		bool flag = WheelTowerModel.Instance.IsTemplateRole(roleId);
		int num2;
		if (!flag)
		{
			num2 = roleDataById.GetLevelData().GetLevel();
		}
		else
		{
			Nullable trialRoleConfig = TrialRoleConfig.Instance.GetTrialRoleConfig(roleId);
			if (!trialRoleConfig.HasValue)
			{
				num2 = 90;
			}
			else
			{
				TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
				num2 = valueOrDefault.Level;
			}
		}
		int num3 = num2;
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(roleId, data.SkillBranchId);
		SetUseFixedAsync(bUseFixedAsync: true);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = roleDataById,
			ItemConfigId = num
		};
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		characterMediumItemGrid.SkinId = roleConfig.SkinId;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { num3 };
		roleConfig = roleDataById.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.ShowCostData = new MediumItemGridCostComponentData
		{
			Cost = roleEnergy,
			Color = TowerData.highColor.Value,
			Text = $"{roleEnergy - roleCost}(-{roleCost})"
		};
		characterMediumItemGrid.SkillBranchIndex = ((roleBranchIndexById >= 0) ? new int?(roleBranchIndexById) : ((int?)null));
		Apply(characterMediumItemGrid);
		SetTemplateIcon(flag);
		SetUpgradeArrow(WheelTowerModel.Instance.IsEnhanceRole(num));
	}
}
