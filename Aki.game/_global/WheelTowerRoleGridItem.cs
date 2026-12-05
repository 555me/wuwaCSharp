using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class WheelTowerRoleGridItem : LoopScrollMediumItemGrid<RoleDataWithBranch>
{
	private int RoleId;

	private Action<int>? ToggleClickCallback;

	protected override void OnStart()
	{
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
	}

	protected override void OnRefresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		if (roleId == 0)
		{
			Apply(new OnlyEmptyItemGrid
			{
				IsClickable = false
			});
			SetSelected(bSelected: false, bForce: true);
			return;
		}
		RoleId = roleId;
		int num = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			return;
		}
		int roleEnergy = WheelTowerModel.Instance.SelectedEnergyInfo.GetRoleEnergy(roleId);
		int roleSlot = WheelTowerModel.Instance.GetRoleSlot(roleId);
		int? index = ((roleSlot == -1) ? ((int?)null) : new int?(roleSlot + 1));
		bool flag = WheelTowerModel.Instance.IsTemplateRole(roleId);
		bool flag2 = roleEnergy <= 0;
		bool value = !flag && !flag2 && WheelTowerModel.Instance.CheckConflict(roleId) != null;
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
		SetUseFixedAsync(bUseFixedAsync: true);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = roleDataById,
			ItemConfigId = num,
			SkinId = roleDataById.GetRoleSkinId(),
			BottomTextId = "Text_LevelShow_Text",
			BottomTextParameter = new object[1] { num3 }
		};
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.ShowCostData = new MediumItemGridCostComponentData
		{
			Cost = roleEnergy,
			Color = ((roleEnergy > 0) ? TowerData.highColor.Value : TowerData.redColor.Value)
		};
		characterMediumItemGrid.Index = index;
		characterMediumItemGrid.IsDisable = flag2;
		characterMediumItemGrid.SkillBranchIndex = ((data.SkillBranchIndex > -1) ? new int?(data.SkillBranchIndex) : ((int?)null));
		Apply(characterMediumItemGrid);
		SetWarningTips(value);
		SetTemplateIcon(flag);
		SetUpgradeArrow(WheelTowerModel.Instance.IsEnhanceRole(num));
		GetItemGridExtendToggle().SetToggleStateForce((EToggleState)(WheelTowerModel.Instance.IsSelectRole(roleId) ? 1 : 0), false, false, false);
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	protected override void OnExtendToggleClicked()
	{
		ToggleClickCallback?.Invoke(RoleId);
	}
}
