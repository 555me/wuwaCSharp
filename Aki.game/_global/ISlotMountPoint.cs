using UnrealEngine;

public interface ISlotMountPoint
{
	AActor GetRoleItemOwner();

	AActor GetPanelRoleItemOwner();

	AActor? GetLikeItemOwner();

	AActor? GetTrialRoleItemOwner();

	UUIItem GetRootItem();

	UUIItem? GetChooseButtonRoot();

	AActor? GetSkillBranchToggleItemOwner();

	IFormationProvider GetProvider();
}
