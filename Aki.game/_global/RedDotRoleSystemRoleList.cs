using System;
using CSharpScript.Game.Common.Event;

public class RedDotRoleSystemRoleList : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int, int, int>(EEventName.RoleLevelUp, OnEventThreeInt);
		EventSystem.Instance.Add<int, int>(EEventName.RoleBreakUp, OnEventTwoInt);
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotRefreshPhantomEquip, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RedDotRoleChange, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.RedDotUnLockPhantom, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RedDotCreateRole, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemDeleteRole, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.PhantomEquip, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
		EventSystem.Instance.Add<int, int>(EEventName.WeaponResonanceSuccess, OnEventTwoInt);
		EventSystem.Instance.Add<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int, int, int>(EEventName.RoleLevelUp, OnEventThreeInt);
		EventSystem.Instance.Remove<int, int>(EEventName.RoleBreakUp, OnEventTwoInt);
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotRefreshPhantomEquip, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RedDotRoleChange, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.RedDotUnLockPhantom, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RedDotCreateRole, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemDeleteRole, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.PhantomEquip, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
		EventSystem.Instance.Remove<int, int>(EEventName.WeaponResonanceSuccess, OnEventTwoInt);
		EventSystem.Instance.Remove<int>(EEventName.RoleOrnamentRedDotRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (RoleModel.Instance.GetRoleInstanceById(uId) == null)
		{
			return false;
		}
		if (RoleSkinModel.Instance.HasRoleSkinRedDotByRoleId(uId))
		{
			return true;
		}
		if (RoleOrnamentModel.Instance.CheckNewlyAcquiredOrnamentHasRedDotByRoleId(uId))
		{
			return true;
		}
		if (RoleModel.Instance.RedDotResonanceTabCondition(uId))
		{
			return true;
		}
		if (!FormationModel.Instance.IsRoleInCurrentFormation(uId))
		{
			return false;
		}
		if (RoleModel.Instance.RedDotAttributeTabBreakUpCondition(uId))
		{
			return true;
		}
		if (WeaponModel.Instance.RedDotWeaponBreachCondition(uId))
		{
			return true;
		}
		if (WeaponModel.Instance.RedDotWeaponResonanceConditionByRole(uId))
		{
			return true;
		}
		if (VisionRecommendModel.Instance.CheckVisionOneKeyEquipRedDot(uId))
		{
			return true;
		}
		if (CalabashSkinModel.Instance.CheckCalabashSkinHasRedDotByRoleId(uId))
		{
			return true;
		}
		return false;
	}

	private void OnEventThreeInt(int configId, int exp, int level)
	{
		EventCheckWithUid(configId);
	}

	private void OnEventTwoInt(int roleId, int level)
	{
		EventCheckWithUid(roleId);
	}
}
