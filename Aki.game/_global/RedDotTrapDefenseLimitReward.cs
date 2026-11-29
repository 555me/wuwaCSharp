using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class RedDotTrapDefenseLimitReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.TrapDefense;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateTrapDefenseLimitReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateTrapDefenseLimitReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TrapDefenseModel.Instance?.RewardData.RedDotLimitReward() ?? false;
	}
}
