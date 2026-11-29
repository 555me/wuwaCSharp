using System;
using CSharpScript.Game.Common.Event;

public class RedDotDangoRole : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotDangoDevelop;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssAddRole, (Action)EventCheck);
		EventSystem.Instance.Add<int, int>(EEventName.OnAbyssDangoLevelUp, OnEventTwoInt);
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnEventTwoInt);
		EventSystem.Instance.Add(EEventName.RefreshAbyssDevelopRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssAddRole, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int>(EEventName.OnAbyssDangoLevelUp, OnEventTwoInt);
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnEventTwoInt);
		EventSystem.Instance.Remove(EEventName.RefreshAbyssDevelopRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return DangoAbyssModel.Instance.GetDangoRoleRedDot(uId);
	}

	private void OnEventTwoInt(int _1, int _2)
	{
		EventCheck();
	}
}
