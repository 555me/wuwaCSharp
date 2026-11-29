using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingDelegation : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MoonChasingRefreshDelegationRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MoonChasingRefreshDelegationRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MoonChasingModel.Instance.CheckDelegationRedDotState();
	}
}
