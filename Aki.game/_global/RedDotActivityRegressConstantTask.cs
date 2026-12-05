using System;
using CSharpScript.Game.Common.Event;

public class RedDotActivityRegressConstantTask : RedDotBase
{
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
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		if (activityData == null || !activityData.HasReachableConstantTask())
		{
			return ActivityRegressModel.Instance.ActivityData?.CheckRegressScoreRewardReached() ?? false;
		}
		return true;
	}
}
