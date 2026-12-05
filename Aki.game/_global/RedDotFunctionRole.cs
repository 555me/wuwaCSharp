using System;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionRole : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewResonanceButton;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MainViewRoleButtonRefreshByRoleSkin, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MainViewRoleButtonRefreshByRoleOrnament, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpdateRoleResonanceDetailView, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MainViewRoleButtonRefreshByRoleSkin, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MainViewRoleButtonRefreshByRoleOrnament, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return RoleModel.Instance.RedDotCondition();
	}
}
