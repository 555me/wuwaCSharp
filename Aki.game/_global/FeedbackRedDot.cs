using System;
using CSharpScript.Game.Common.Event;

public class FeedbackRedDot : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.FeedbackRewardRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.FeedbackRewardRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FeedbackRewardModel.Instance.CheckRedDot();
	}
}
