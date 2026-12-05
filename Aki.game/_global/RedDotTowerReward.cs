using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;

public class RedDotTowerReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotTowerReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotTowerReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (TowerModel.Instance.CanGetReward())
		{
			AdventureGuideModel.Instance?.ReportPeriodicActivityRewardAppear(EDungeonSubType.LoopTower);
		}
		else
		{
			AdventureGuideModel.Instance?.ReportPeriodicActivityRewardClear(EDungeonSubType.LoopTower);
		}
		return TowerModel.Instance.CanGetReward();
	}
}
