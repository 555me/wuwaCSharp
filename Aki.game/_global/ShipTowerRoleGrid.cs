using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class ShipTowerRoleGrid : LoopScrollMediumItemGrid<RoleDataBase>
{
	public Func<int, bool>? IsHighlightIndex;

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = data.GetLevelData();
		int dataId = data.GetDataId();
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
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
		characterMediumItemGrid.HalfAreaInfo = ShipTowerModel.Instance.GetAllTeamRoleData(dataId);
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay >= 0) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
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

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
