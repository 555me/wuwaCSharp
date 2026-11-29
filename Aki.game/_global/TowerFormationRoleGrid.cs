using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class TowerFormationRoleGrid : LoopScrollMediumItemGrid<RoleDataBase>
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = data.GetLevelData();
		int dataId = data.GetDataId();
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
		TowerModel instance = TowerModel.Instance;
		int roleRemainCost = instance.GetRoleRemainCost(dataId, instance.CurrentSelectDifficulties);
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(instance.CurrentSelectFloor);
		int num;
		if (!towerInfo.HasValue)
		{
			num = 0;
		}
		else
		{
			TowerConfig valueOrDefault = towerInfo.GetValueOrDefault();
			num = valueOrDefault.Cost;
		}
		int num2 = num;
		bool floorIncludeRole = instance.GetFloorIncludeRole(dataId, instance.CurrentSelectFloor);
		int num3 = (floorIncludeRole ? roleRemainCost : (roleRemainCost - num2));
		int teamSlot = GetTeamSlot(dataId);
		int? index = ((teamSlot > 0) ? new int?(teamSlot) : ((int?)null));
		bool flag = instance.IsRoleCostEnough(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.IsTrialRoleVisible = data.IsTrialRole();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { levelData.GetLevel() };
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsRecommendVisible = false;
		characterMediumItemGrid.Index = index;
		characterMediumItemGrid.IsDisable = !flag;
		characterMediumItemGrid.ShowCostData = new MediumItemGridCostComponentData
		{
			Cost = num3,
			Color = ((num3 >= 4) ? TowerData.highColor : TowerData.lowColor).Value,
			BeforeCost = (floorIncludeRole ? ((int?)null) : new int?(roleRemainCost)),
			BeforeColor = (floorIncludeRole ? ((Nullable)null) : ((roleRemainCost >= 4) ? TowerData.highColor : TowerData.lowColor))
		};
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay > -1) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
		if (data.IsTrialRole())
		{
			SetLevelAndLock(null, null);
		}
		else
		{
			bool value = data == null || !BattleTeamModel.Instance.Context.CanAddRoleToEditTeam(dataId);
			SetLevelAndLock(null, value);
		}
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}

	public void OnForceSelected()
	{
		SetSelected(bSelected: true, bForce: true);
	}

	private int GetTeamSlot(int roleId)
	{
		foreach (KeyValuePair<int, RoleDataBase> item in RoleSelectModel.Instance.RoleIndexMap)
		{
			if (item.Value.GetDataId() == roleId)
			{
				return item.Key;
			}
		}
		return -1;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
