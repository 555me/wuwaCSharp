using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BossPiling;

public class RedDotBossPilingReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnBossPilingReward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnBossPilingReward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BossPilingModel.Instance.GetActivityData()?.CheckTaskRedDot() ?? false;
	}
}
