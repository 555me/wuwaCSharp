using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.RoleUi;

public class BattleTeamContextValidator : IFormationValidator
{
	public bool CanJoinTeam(int roleId, int formationId)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (RoleUtils.IsSpecialTrialRole(roleId) && !instance.CanUseSpecialTrialRole)
		{
			return false;
		}
		if (!instance.IsInBattleTeam(roleId))
		{
			return instance.Context.CanAddRoleToEditTeam(roleId);
		}
		return false;
	}

	public bool IsNeedRevive(int roleId, int formationId)
	{
		if (TowerModel.Instance.IsOpenFloorFormation())
		{
			return false;
		}
		if (LordGymController.Instance.IsInLordGymDungeon())
		{
			return false;
		}
		if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
		{
			return false;
		}
		if (!GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		bool flag = BattleTeamModel.Instance.IsInBattleTeam(roleId);
		if (RoleModel.Instance.GetRoleDataById(roleId)?.IsTrialRole() != true && !flag && FormationModel.Instance.IsRoleDead(roleId))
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
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleSlotData currentEditRoleSlotData = instance.CurrentEditRoleSlotData;
		EEditResultType editResultType = GetEditResultType(roleId);
		int parentRolePositionInEditBattleTeam = instance.GetParentRolePositionInEditBattleTeam(roleId);
		if (editResultType != EEditResultType.GoDown && parentRolePositionInEditBattleTeam != -1 && parentRolePositionInEditBattleTeam != editPosition)
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
			return false;
		}
		if (instance.Context.IsMultiInstanceDungeon && currentEditRoleSlotData != null && currentEditRoleSlotData.RoleConfigId == roleId && instance.GetPlayerRoleNumber(currentEditRoleSlotData?.RoleData?.PlayerId) < 2)
		{
			ScrollingTipsController.Instance.ShowTipsById("BattleTeamCanNotDownAllRole");
			return false;
		}
		if (instance.CanUseSpecialTrialRole)
		{
			int value = editPosition - 1;
			List<int> selfRoleSlotDataRoleIdList = instance.SelfRoleSlotDataRoleIdList;
			if (RoleUtils.HasMultiTrialRole(roleId, selfRoleSlotDataRoleIdList.ToArray(), value))
			{
				ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamMultiTrialRole");
				return false;
			}
			if (RoleUtils.HasSameRole(roleId, selfRoleSlotDataRoleIdList.ToArray(), value))
			{
				ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamSameRole");
				return false;
			}
		}
		return true;
	}

	public bool IsConfirmButtonEnable(int roleId, int formationId, int editPosition)
	{
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleData battleRoleData = instance.CurrentEditRoleSlotData?.RoleData;
		if (!instance.Context.CanAddRoleToEditTeam(roleId) && roleId <= 100000)
		{
			return false;
		}
		return GetEditResultType(roleId) switch
		{
			EEditResultType.GoDown => true, 
			EEditResultType.GoUp => true, 
			EEditResultType.InOtherSlot => battleRoleData != null, 
			_ => true, 
		};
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
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleSlotData currentEditRoleSlotData = instance.CurrentEditRoleSlotData;
		if (!instance.Context.CanAddRoleToEditTeam(roleId) && roleId <= 100000)
		{
			return "JoinText";
		}
		switch (GetEditResultType(roleId))
		{
		case EEditResultType.GoDown:
			return "GoDownText";
		case EEditResultType.GoUp:
			if (!currentEditRoleSlotData.HasRole)
			{
				return "JoinText";
			}
			return "ChangeText";
		case EEditResultType.InOtherSlot:
			return "ChangeText";
		default:
			return "JoinText";
		}
	}

	public EEditResultType GetEditResultType(int roleConfigId)
	{
		if (roleConfigId == 0)
		{
			return EEditResultType.SelectedNone;
		}
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleSlotData currentEditRoleSlotData = instance.CurrentEditRoleSlotData;
		if (currentEditRoleSlotData == null)
		{
			return EEditResultType.None;
		}
		if (currentEditRoleSlotData.RoleConfigId == roleConfigId)
		{
			return EEditResultType.GoDown;
		}
		if (instance.HasSameConfigIdInAnyOwnRoleSlot(roleConfigId))
		{
			return EEditResultType.InOtherSlot;
		}
		return EEditResultType.GoUp;
	}
}
