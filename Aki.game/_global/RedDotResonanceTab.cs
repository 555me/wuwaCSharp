using System;
using CSharpScript.Game.Common.Event;

public class RedDotResonanceTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return RoleModel.Instance.RedDotResonanceTabCondition(uId);
	}
}
