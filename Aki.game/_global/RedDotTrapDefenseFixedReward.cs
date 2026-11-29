using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class RedDotTrapDefenseFixedReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.TrapDefense;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateTrapDefenseFixedReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateTrapDefenseFixedReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TrapDefenseModel.Instance?.RewardData.RedDotFixedReward() ?? false;
	}
}
