using System;
using CSharpScript.Game.Common.Event;

public class RedDotActivityRecallTaskEntryButton : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.CheckHaveTaskRewardCanGet() && !activityData.CheckRegressScoreRewardReached() && !ActivityRegressModel.Instance.ShouldShowDoubleDropRedDot())
		{
			return activityData.HasReachableCultivateTask();
		}
		return true;
	}
}
