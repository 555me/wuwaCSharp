using System;
using CSharpScript.Game.Common.Event;

public class RedDotMowingRiskReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MowingRiskOnRefreshRewardRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MowingRiskOnRefreshRewardRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MowingRiskModel.Instance.HasAnyReward;
	}
}
