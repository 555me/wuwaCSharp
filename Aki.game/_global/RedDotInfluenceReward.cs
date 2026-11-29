using System;
using CSharpScript.Game.Common.Event;

public class RedDotInfluenceReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.InfluenceReputation;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RedDotInfluence, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RedDotInfluence, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InfluenceReputationModel.Instance.RedDotInfluenceRewardCondition(uId);
	}
}
