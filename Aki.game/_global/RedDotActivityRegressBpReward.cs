using System;
using CSharpScript.Game.Common.Event;

public class RedDotActivityRegressBpReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.ActivityRegressBp;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityRegressModel.Instance.ActivityData?.CheckRegressScoreRewardReached() ?? false;
	}
}
