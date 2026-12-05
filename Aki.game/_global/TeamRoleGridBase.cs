using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Module.InstanceDungeon;

public class TeamRoleGridBase : LoopScrollMediumItemGrid<RoleDataBase>
{
	public virtual Func<int, bool>? IsHighlightIndex { get; set; }

	public virtual Func<int, bool>? IsShowGray { get; set; }

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = data.GetLevelData();
		int dataId = data.GetDataId();
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		bool value = data.IsTrialRole();
		bool? highlightIndex = IsHighlightIndex?.Invoke(roleIndex);
		bool value2 = false;
		bool value3 = false;
		if (InstanceDungeonEntranceModel.Instance.SelectInstanceId != 0)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.SelectInstanceId);
			InstanceDungeon value4 = config.Value;
			int[] array = value4.RecommendRole();
			value2 = array != null && Array.IndexOf(array, data.GetRoleId()) >= 0;
			value4 = config.Value;
			int[] array2 = value4.RecommendRoleBottom();
			value3 = array2 != null && Array.IndexOf(array2, data.GetRoleId()) >= 0;
		}
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.IsTrialRoleVisible = value;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { levelData.GetLevel() };
		characterMediumItemGrid.Index = ((roleIndex > 0) ? new int?(roleIndex) : ((int?)null));
		characterMediumItemGrid.HighlightIndex = highlightIndex;
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsRecommendVisible = value2;
		characterMediumItemGrid.IsRecommendBottomVisible = value3;
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay > -1) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		CharacterMediumItemGrid baseParameter = characterMediumItemGrid;
		Apply(GetRoleParameters(baseParameter, data));
		ExtraRefreshFunc(data);
		if (data.IsTrialRole())
		{
			SetLevelAndLock(null, null);
		}
		else
		{
			bool value5 = data == null || !BattleTeamModel.Instance.Context.CanAddRoleToEditTeam(dataId);
			SetLevelAndLock(null, value5);
		}
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}

	protected virtual CharacterMediumItemGrid GetRoleParameters(CharacterMediumItemGrid baseParameter, RoleDataBase data)
	{
		return baseParameter;
	}

	protected virtual void ExtraRefreshFunc(RoleDataBase data)
	{
	}

	public virtual void OnForceSelected()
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
}
