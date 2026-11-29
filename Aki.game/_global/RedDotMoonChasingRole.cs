using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingRole : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MoonChasingDelegation;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshRoleRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshRoleRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MoonChasingModel.Instance.CheckRoleRedDotState();
	}
}
