using System;
using CSharpScript.Game.Common.Event;

public class RedDotBattlePassWeekTaskTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattlePassTask;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BattlePassModel.Instance.CheckHasTaskWaitTakeWithType(EBattlePassTaskUpdateState.EveryWeek);
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.UpdateBattlePassTaskEvent, (Action)EventCheck);
		EventSystem.Instance.Add<bool>(EEventName.ReceiveBattlePassTaskEvent, OnReceiveBattlePassTaskEvent);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.UpdateBattlePassTaskEvent, (Action)EventCheck);
		EventSystem.Instance.Remove<bool>(EEventName.ReceiveBattlePassTaskEvent, OnReceiveBattlePassTaskEvent);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	private void OnReceiveBattlePassTaskEvent(bool isWeekUpdate)
	{
		EventCheck();
	}
}
