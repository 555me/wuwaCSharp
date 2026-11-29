using System;
using CSharpScript.Game.Common.Event;

public class RedDotMowingRiskBuffAll : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MowingRiskOnRefreshBuffAllRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MowingRiskOnRefreshBuffAllRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
