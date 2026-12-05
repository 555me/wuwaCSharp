using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CiacconaGal;

public class RedDotCiacconaProgressReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnCiacconaRewardDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaRewardDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CiacconaGalModel.Instance.HasAnyProgressReward();
	}
}
