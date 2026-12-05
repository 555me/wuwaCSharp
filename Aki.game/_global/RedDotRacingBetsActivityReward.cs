using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;

public class RedDotRacingBetsActivityReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsRewardRefresh, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnRacingBetsDataRefresh, (Delegate)new Action<RacingBetsSeasonData>(OnRacingBetsDataRefresh));
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsRewardRefresh, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDataRefresh, (Delegate)new Action<RacingBetsSeasonData>(OnRacingBetsDataRefresh));
	}

	protected override bool OnCheck(int uId = 0)
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData == null)
		{
			return false;
		}
		RacingBetsGroupRewardData groupRewardData = racingBetsSeasonData.GetGroupRewardData(ERacingBetsRewardType.BetsCount);
		RacingBetsGroupRewardData groupRewardData2 = racingBetsSeasonData.GetGroupRewardData(ERacingBetsRewardType.DailyEarn);
		if (!groupRewardData.CanReceiveRewards())
		{
			return groupRewardData2.CanReceiveRewards();
		}
		return true;
	}

	private void OnRacingBetsDataRefresh(RacingBetsSeasonData seasonData)
	{
		EventCheck();
	}
}
