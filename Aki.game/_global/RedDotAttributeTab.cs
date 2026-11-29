using System;
using CSharpScript.Game.Common.Event;

public class RedDotAttributeTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add<int, int>(EEventName.RoleBreakUp, OnRoleBreakUp);
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int>(EEventName.RoleBreakUp, OnRoleBreakUp);
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.ActiveRole, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RoleSkinRedDotRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!RoleModel.Instance.RedDotAttributeTabBreakUpCondition(uId) && !RoleSkinModel.Instance.HasRoleSkinRedDotByRoleId(uId) && !CalabashSkinModel.Instance.CheckCalabashSkinHasRedDotByRoleId(uId) && !RoleOrnamentModel.Instance.CheckNewlyAddedOrnamentHasRedDotByRoleId(uId))
		{
			return RoleOrnamentModel.Instance.CheckNewlyAcquiredOrnamentHasRedDotByRoleId(uId);
		}
		return true;
	}

	private void OnRoleLevelUp(int roleId, int oldLevel, int newLevel)
	{
		EventCheckWithUid(roleId);
	}

	private void OnRoleBreakUp(int roleId, int level)
	{
		EventCheckWithUid(roleId);
	}
}
