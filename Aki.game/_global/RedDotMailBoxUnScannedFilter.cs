using System;
using CSharpScript.Game.Common.Event;

public class RedDotMailBoxUnScannedFilter : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.SwitchUnfinishedFlag, (Action)EventCheck);
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.SwitchUnfinishedFlag, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MailModel.Instance.UnScannedRedPoint();
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		EventCheck();
	}
}
