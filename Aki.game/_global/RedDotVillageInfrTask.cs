using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.VillageInfr;

public class RedDotVillageInfrTask : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.VillageInfr;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.VillageInfrActivityTaskDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.VillageInfrScoreRewardDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.VillageInfrActivityTaskDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.VillageInfrScoreRewardDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!VillageInfrModel.Instance.GetTaskRedDot())
		{
			return VillageInfrModel.Instance.HasScoreReward();
		}
		return true;
	}
}
