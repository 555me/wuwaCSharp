using System;
using CSharpScript.Game.Common.Event;

public class RedDotTowerRewardByDifficulties : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRewardReceived, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RedDotTowerRewardByDifficulties, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRewardReceived, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RedDotTowerRewardByDifficulties, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		switch ((ETowerRewardRedDotType)uId)
		{
		case ETowerRewardRedDotType.HighRisk:
			return TowerModel.Instance.CanGetRewardByDifficulties(2);
		case ETowerRewardRedDotType.LowRisk:
			return TowerModel.Instance.CanGetRewardByDifficulties(1);
		case ETowerRewardRedDotType.VariationRisk:
		{
			int loopTowerIsClickSeason = TowerModel.Instance.GetLoopTowerIsClickSeason();
			if (!TowerModel.Instance.CanGetRewardByDifficulties(3))
			{
				return loopTowerIsClickSeason < TowerModel.Instance.CurrentSeason;
			}
			return true;
		}
		case ETowerRewardRedDotType.LowAndHighAndOverLockRisk:
		{
			bool flag = TowerModel.Instance.CanGetRewardByDifficulties(1);
			bool flag2 = TowerModel.Instance.CanGetRewardByDifficulties(2);
			bool flag3 = TowerModel.Instance.CanGetRewardByDifficulties(4);
			return flag | flag2 | flag3;
		}
		case ETowerRewardRedDotType.OverLockRisk:
			return TowerModel.Instance.CanGetRewardByDifficulties(4);
		default:
			return false;
		}
	}
}
