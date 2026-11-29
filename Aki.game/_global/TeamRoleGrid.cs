using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Module.InstanceDungeon;

public class TeamRoleGrid : TeamRoleGridBase
{
	public override Func<int, bool>? IsHighlightIndex { get; set; }

	public override Func<int, bool>? IsShowGray { get; set; }

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = data.GetLevelData();
		int dataId = data.GetDataId();
		FormationModel instance = FormationModel.Instance;
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		bool flag = false;
		bool flag2 = data.IsTrialRole();
		if (!flag2 && !TowerModel.Instance.IsOpenFloorFormation() && !LordGymController.Instance.IsInLordGymDungeon() && !MowingTowerModel.Instance.IsOpenMowingTowerFormation() && !MapRogueController.Instance.CheckInMapRogueInstance())
		{
			flag = instance.IsRoleDead(dataId);
		}
		bool? highlightIndex = IsHighlightIndex?.Invoke(roleIndex);
		bool value = false;
		bool value2 = false;
		if (InstanceDungeonEntranceModel.Instance.SelectInstanceId > 0)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.SelectInstanceId);
			if (config.HasValue)
			{
				InstanceDungeon value3 = config.Value;
				int[] array = value3.RecommendRole();
				value = array != null && Array.IndexOf(array, data.GetRoleId()) >= 0;
				value3 = config.Value;
				int[] array2 = value3.RecommendRoleBottom();
				value2 = array2 != null && Array.IndexOf(array2, data.GetRoleId()) >= 0;
			}
		}
		List<int> otherHalfAreaRoleList = MowingTowerModel.Instance.OtherHalfAreaRoleList;
		HaveAreaInfo halfAreaInfo = ((otherHalfAreaRoleList != null && otherHalfAreaRoleList.Contains(dataId)) ? new HaveAreaInfo
		{
			BelongTo = (ETeamBelong)(1 - MowingTowerModel.Instance.CurrentOptionArea)
		} : null);
		bool flag3 = (IsShowGray?.Invoke(data.GetDataId()) ?? false) & flag;
		MediumItemGridCostComponentData showCostData = null;
		if (TowerModel.Instance.IsOpenFloorFormation() && !flag3)
		{
			int roleRemainCost = TowerModel.Instance.GetRoleRemainCost(dataId, TowerModel.Instance.CurrentSelectDifficulties);
			showCostData = new MediumItemGridCostComponentData
			{
				Cost = roleRemainCost,
				Color = ((roleRemainCost >= 4) ? TowerData.highColor.Value : TowerData.lowColor.Value)
			};
		}
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.IsTrialRoleVisible = flag2;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { levelData.GetLevel() };
		characterMediumItemGrid.Index = ((roleIndex > 0) ? new int?(roleIndex) : ((int?)null));
		characterMediumItemGrid.HighlightIndex = highlightIndex;
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.ShowCostData = showCostData;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsDisable = flag;
		characterMediumItemGrid.IsRecommendVisible = value;
		characterMediumItemGrid.HalfAreaInfo = halfAreaInfo;
		characterMediumItemGrid.IsShowWeeklyRogueTag = WeeklyRogueModel.Instance.IsWeeklyRogueOpen() && WeeklyRogueModel.Instance.CheckIsRecommendRole(dataId);
		characterMediumItemGrid.IsRecommendBottomVisible = value2;
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay > -1) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
		if (data.IsTrialRole())
		{
			SetLevelAndLock(null, null);
		}
		else
		{
			bool value4 = data == null || !BattleTeamModel.Instance.Context.CanAddRoleToEditTeam(dataId);
			SetLevelAndLock(null, value4);
		}
		int[] addLevel = MowingTowerModel.Instance.AddLevel;
		if (addLevel != null && addLevel.Length != 0)
		{
			bool flag4 = data.GetLevelData().GetLevel() < addLevel[0];
			if ((addLevel[0] != -1) & flag4)
			{
				SetAddLevelComponent(addLevel[0], flag4);
			}
		}
		int[] addLevel2 = HonamiStoryModel.Instance.AddLevel;
		if (addLevel2 != null && addLevel2.Length != 0)
		{
			bool flag5 = data.GetLevelData().GetLevel() < addLevel2[0];
			if ((addLevel2[0] != -1) & flag5)
			{
				SetAddLevelComponent(addLevel2[0], flag5);
			}
		}
		SetIsDisable(flag3);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}

	public override void OnForceSelected()
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void SetAddLevelComponent(int addLevel, bool isShow)
	{
		if (Data is RoleDataBase roleDataBase)
		{
			int num = Math.Max(roleDataBase.GetLevelData().GetLevel(), addLevel);
			ItemGridComponent component = RefreshComponent(typeof(RogueAddLevelComponent), true, num);
			SetComponentVisible(component, isShow);
			if (num > 0)
			{
				SetBottomTextVisible(bVisible: false);
			}
		}
	}
}
