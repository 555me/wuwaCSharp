using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;

public class RedDotRacingBetsActivityInternalReward : RedDotBase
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
		return RacingBetsModel.Instance.GetRacingBetsSeasonData()?.GetGroupRewardData(ERacingBetsRewardType.DailyGameEarn).CanReceiveRewards() ?? false;
	}

	private void OnRacingBetsDataRefresh(RacingBetsSeasonData seasonData)
	{
		EventCheck();
	}
}
