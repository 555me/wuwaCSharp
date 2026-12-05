using System;

public class FormationSkillBranchToggleHandler
{
	private readonly Func<CommonRoleSkillBranchSwitchItem?> GetToggleItem;

	private int CurrentConfigId;

	private IRoleSlotDisplayData.SkillBranchData? LastBranchDto;

	public FormationSkillBranchToggleHandler(Func<CommonRoleSkillBranchSwitchItem?> getToggleItem)
	{
		GetToggleItem = getToggleItem;
	}

	public void Refresh(int configId, IRoleSlotDisplayData.SkillBranchData? branch)
	{
		CurrentConfigId = configId;
		LastBranchDto = branch;
		ApplyDto(branch);
	}

	public void Clear()
	{
		CurrentConfigId = 0;
		LastBranchDto = null;
		GetToggleItem()?.SetUiActive(visibility: false);
	}

	public void ApplyLastDto()
	{
		ApplyDto(LastBranchDto);
	}

	public void OnRoleSkillBranchChanged(int roleId)
	{
		if (roleId == CurrentConfigId && LastBranchDto != null && (!LastBranchDto.IsMulti || LastBranchDto.IsSelf))
		{
			int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(roleId);
			if (roleSkillBranchIndexInCurrentGamePlay < 0)
			{
				GetToggleItem()?.SetUiActive(visibility: false);
				return;
			}
			LastBranchDto.ActiveBranchIndex = roleSkillBranchIndexInCurrentGamePlay;
			ApplyDto(LastBranchDto);
		}
	}

	public void SwitchBranchHandler(int skillBranch)
	{
		if (CurrentConfigId > 0)
		{
			FormationNetHandler.RequestSwitchSkillBranch(CurrentConfigId, skillBranch, (int oppositeIndex) =>
			{
				GetToggleItem()?.SetActiveBranchIndex(oppositeIndex);
			});
		}
	}

	private void ApplyDto(IRoleSlotDisplayData.SkillBranchData? branch)
	{
		CommonRoleSkillBranchSwitchItem commonRoleSkillBranchSwitchItem = GetToggleItem();
		if (commonRoleSkillBranchSwitchItem != null)
		{
			if (branch == null || branch.IsHiddenByInstSubType)
			{
				commonRoleSkillBranchSwitchItem.SetUiActive(visibility: false);
				return;
			}
			commonRoleSkillBranchSwitchItem.SetUiActive(visibility: true);
			commonRoleSkillBranchSwitchItem.SetToggleInteractive(!branch.IsMulti || branch.IsSelf);
			commonRoleSkillBranchSwitchItem.SetActiveBranchIndex(branch.ActiveBranchIndex);
			commonRoleSkillBranchSwitchItem.RefreshIcon(OnRefreshIcon);
		}
	}

	private string OnRefreshIcon(int index)
	{
		return FormationConfig.Instance.GetSkillBranchIcon(CurrentConfigId, index);
	}
}
