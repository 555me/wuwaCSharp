using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;

public class RedDotFlagChallengeActivityReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnFlagChallengeTaskUpdate));
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnFlagChallengeTaskUpdate));
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FlagChallengeModel.Instance.GetFlagChallengeData(uId)?.HasCanReceiveTask() ?? false;
	}

	private void OnFlagChallengeTaskUpdate(int activityId)
	{
		EventCheck();
	}
}
