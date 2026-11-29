using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.VillageInfr;

public class RedDotVillageInfr : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.VillageInfrVillageDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.VillageInfrActivityTaskDataUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.VillageInfrScoreRewardDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.VillageInfrVillageDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		VillageInfrModel instance = VillageInfrModel.Instance;
		if (!instance.HasTreeCanLevelUp() && !instance.GetCanVillageLevelUp() && !instance.HasScoreReward())
		{
			return instance.GetTaskRedDot();
		}
		return true;
	}
}
