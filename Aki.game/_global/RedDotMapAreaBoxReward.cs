using System;
using CSharpScript.Game.Common.Event;

public class RedDotMapAreaBoxReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MapAreaExplore;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateMapAreaBoxReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateMapAreaBoxReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ExploreProgressModel.Instance.GetIsRedDotAreaRewardBox;
	}
}
