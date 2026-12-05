using System;
using CSharpScript.Game.Common.Event;

public class RedDotDangoMonopolyRound : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.DangoMonopoly;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateDangoMonopolyRound, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateDangoMonopolyRound, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityDangoMonopolyController.Instance.GetData()?.IsRoundReward() ?? false;
	}
}
