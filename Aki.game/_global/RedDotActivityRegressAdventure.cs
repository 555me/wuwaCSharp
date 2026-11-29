using System;
using CSharpScript.Game.Common.Event;

public class RedDotActivityRegressAdventure : RedDotBase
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
		bool? flag = ActivityRegressModel.Instance.ActivityData?.CheckAdventureRedDot();
		ActivityNewPlayerSupportData activityData = ActivityNewPlayerSupportController.Instance.ActivityData;
		if (activityData == null)
		{
			return flag == true;
		}
		if (flag != true)
		{
			return activityData.IsAdventureEntranceRedDot();
		}
		return true;
	}
}
