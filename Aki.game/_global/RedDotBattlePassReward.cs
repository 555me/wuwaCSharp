using System;
using CSharpScript.Game.Common.Event;

public class RedDotBattlePassReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattlePass;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BattlePassModel.Instance.CheckHasRewardWaitTake();
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int?>(EEventName.GetBattlePassRewardEvent, OnGetBattlePassRewardEvent);
		EventSystem.Instance.Add(EEventName.ReceiveBattlePassDataEvent, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnBattlePassLevelUpEvent, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int?>(EEventName.GetBattlePassRewardEvent, OnGetBattlePassRewardEvent);
		EventSystem.Instance.Remove(EEventName.ReceiveBattlePassDataEvent, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnBattlePassLevelUpEvent, (Action)EventCheck);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	private void OnGetBattlePassRewardEvent(int? gridIndex)
	{
		EventCheck();
	}
}
