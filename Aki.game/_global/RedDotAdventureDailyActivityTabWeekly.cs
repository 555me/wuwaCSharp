using System;
using CSharpScript.Game.Common.Event;

public class RedDotAdventureDailyActivityTabWeekly : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.AdventureDailyActivityTab;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WeeklyChallengeRefresh, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeRewardStateChanged, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeScoreChanged, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeRefreshRedDotChanged, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeRefresh, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeRewardStateChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeScoreChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeRefreshRedDotChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.AdventureGuide) || !FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge) || WeeklyChallengeModel.Instance.WeeklyConfigId == 0)
		{
			return false;
		}
		long weeklyEndTime = WeeklyChallengeModel.Instance.WeeklyEndTime;
		if (weeklyEndTime <= 0)
		{
			return false;
		}
		if (DailyActivityModel.Instance.GetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab.Weekly).GetValueOrDefault() != weeklyEndTime)
		{
			return true;
		}
		return WeeklyChallengeModel.Instance.CheckIsRewardWaitTake();
	}
}
