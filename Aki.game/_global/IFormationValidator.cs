using System.Collections.Generic;

public interface IFormationValidator
{
	bool CanJoinTeam(int roleId, int formationId);

	bool IsNeedRevive(int roleId, int formationId);

	bool CanSelectRole(int roleId, IReadOnlyList<int> selectedRoleIds);

	bool CanQuickSelectConfirm(IReadOnlyList<int> selectedRoleIds, int formationId);

	bool ConfirmCheck(int roleId, int formationId, int editPosition);

	bool IsConfirmButtonEnable(int roleId, int formationId, int editPosition);

	string? GetConfirmButtonTextId(int roleId, int formationId, int editPosition);
}
