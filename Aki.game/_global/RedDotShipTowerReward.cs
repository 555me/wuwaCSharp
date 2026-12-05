using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;

public class RedDotShipTowerReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.ShipTower;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateShipTowerReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateShipTowerReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		bool flag = ShipTowerModel.Instance.IsCanReceiveAward();
		if (flag)
		{
			AdventureGuideModel.Instance.ReportPeriodicActivityRewardAppear(EDungeonSubType.ShipTower);
			return flag;
		}
		AdventureGuideModel.Instance.ReportPeriodicActivityRewardClear(EDungeonSubType.ShipTower);
		return flag;
	}
}
