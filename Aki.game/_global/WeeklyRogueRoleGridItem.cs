using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class WeeklyRogueRoleGridItem : LoopScrollMediumItemGrid<RoleDataBase>
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.BottomTextId = (data.IsTrialRole() ? "WeRougeFormationMissingRole" : "Text_LevelShow_Text");
		characterMediumItemGrid.BottomTextParameter = (data.IsTrialRole() ? null : new object[1] { data.GetLevelData().GetLevel() });
		characterMediumItemGrid.Index = ((roleIndex > 0) ? new int?(roleIndex) : ((int?)null));
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsDisable = data.IsTrialRole();
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay > -1) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void OnForceSelected(bool bSelected)
	{
		SetSelected(bSelected, bForce: true);
	}

	public override object GetKey(RoleDataBase data, int gridIndex)
	{
		return data.GetDataId();
	}
}
