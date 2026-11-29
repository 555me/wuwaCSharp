using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;

public class FormationContextValidator : IFormationValidator
{
	public bool CanJoinTeam(int roleId, int formationId)
	{
		return !FormationModel.Instance.IsInEditingFormation(formationId, roleId);
	}

	public bool IsNeedRevive(int roleId, int formationId)
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		FormationModel instance = FormationModel.Instance;
		bool flag = instance.IsInEditingFormation(formationId, roleId);
		if (RoleModel.Instance?.GetRoleDataById(roleId)?.IsTrialRole() != true && !flag && instance.IsRoleDead(roleId))
		{
			return true;
		}
		return false;
	}

	public bool CanSelectRole(int roleId, IReadOnlyList<int> selectedRoleIds)
	{
		int[] array = new int[selectedRoleIds.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = selectedRoleIds[i];
		}
		if (RoleUtils.HasMultiTrialRole(roleId, array))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamMultiTrialRole");
			return false;
		}
		if (RoleUtils.HasSameRole(roleId, array))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamSameRole");
			return false;
		}
		return true;
	}

	public bool CanQuickSelectConfirm(IReadOnlyList<int> selectedRoleIds, int formationId)
	{
		FormationModel instance = FormationModel.Instance;
		if (formationId != instance.CurrentFormationId)
		{
			return true;
		}
		if (selectedRoleIds.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleEmpty");
			return false;
		}
		bool flag = true;
		foreach (int selectedRoleId in selectedRoleIds)
		{
			if (!instance.IsRoleDead(selectedRoleId))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditFormationAllDead");
			return false;
		}
		return true;
	}

	public bool ConfirmCheck(int roleId, int formationId, int editPosition)
	{
		if (IsNeedRevive(roleId, formationId))
		{
			BuffItemControl.Instance.TryUseResurrectionItem(roleId);
			return false;
		}
		FormationModel instance = FormationModel.Instance;
		bool flag = instance.IsInEditingFormation(formationId, roleId);
		bool flag2 = instance.CurrentFormationId == formationId;
		int[] editingRoleIdList = instance.GetEditingRoleIdList(formationId);
		bool flag3 = editingRoleIdList.Length == 1;
		if (flag2 & flag & flag3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleEmpty");
			return false;
		}
		int value = editPosition - 1;
		if (RoleUtils.HasMultiTrialRole(roleId, editingRoleIdList, value))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamMultiTrialRole");
			return false;
		}
		if (RoleUtils.HasSameRole(roleId, editingRoleIdList, value))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamSameRole");
			return false;
		}
		return true;
	}

	public bool IsConfirmButtonEnable(int roleId, int formationId, int editPosition)
	{
		FormationModel instance = FormationModel.Instance;
		bool flag = instance.IsInEditingFormation(formationId, roleId);
		if (instance.GetEditingRoleIdList(formationId).Length == 0)
		{
			return true;
		}
		if (instance.GetEditingRoleId(formationId, editPosition) <= 0 && flag)
		{
			return false;
		}
		return true;
	}

	public string? GetConfirmButtonTextId(int roleId, int formationId, int editPosition)
	{
		if (roleId == 0)
		{
			return null;
		}
		if (IsNeedRevive(roleId, formationId))
		{
			return "EditBattleTeamRevive";
		}
		FormationModel instance = FormationModel.Instance;
		bool flag = instance.IsInEditingFormation(formationId, roleId);
		int editingRolePosition = instance.GetEditingRolePosition(formationId, roleId);
		if (instance.GetEditingRoleIdList(formationId).Length == 0)
		{
			return "JoinText";
		}
		if (instance.GetEditingRoleId(formationId, editPosition) <= 0)
		{
			if (flag)
			{
				return "ChangeText";
			}
			return "JoinText";
		}
		if (!flag)
		{
			return "ChangeText";
		}
		if (editingRolePosition == 0)
		{
			return "JoinText";
		}
		if (editingRolePosition == editPosition)
		{
			return "GoDownText";
		}
		return "ChangeText";
	}
}
