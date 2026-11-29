using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoonChasingReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MoonChasingRewardAndShop;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.TakenRewardTargetData, OnTakenRewardTargetData);
		EventSystem.Instance.Add(EEventName.RefreshRewardTargetData, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.TakenRewardTargetData, OnTakenRewardTargetData);
		EventSystem.Instance.Remove(EEventName.RefreshRewardTargetData, (Action)EventCheck);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityMoonChasingController.Instance.RefreshActivityRedDot();
		return MoonChasingRewardModel.Instance.GetAllTaskDataRedDotState(withSpecialReward: true);
	}

	private void OnTakenRewardTargetData(int _)
	{
		EventCheck();
	}
}
