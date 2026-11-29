using System;
using CSharpScript.Game.Common.Event;

public class RedDotAdventureDailyActivityTabDaily : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.AdventureDailyActivityTab;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.DailyActivityRefresh, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.DailyActivityStateNotify, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.DailyActivityMainTabOpened, OnDailyActivityMainTabOpened);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.DailyActivityRefresh, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.DailyActivityStateNotify, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.DailyActivityMainTabOpened, OnDailyActivityMainTabOpened);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
	}

	private void OnDailyActivityMainTabOpened(int tab)
	{
		EventCheck();
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(EFunctionType.AdventureGuide) || !FunctionModel.Instance.IsOpen(EFunctionType.DailyActivity))
		{
			return false;
		}
		long dayEndTime = DailyActivityModel.Instance.DayEndTime;
		if (dayEndTime <= 0)
		{
			return false;
		}
		if (DailyActivityModel.Instance.GetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab.Daily).GetValueOrDefault() != dayEndTime)
		{
			return true;
		}
		return DailyActivityModel.Instance.CheckIsRewardWaitTake();
	}
}
