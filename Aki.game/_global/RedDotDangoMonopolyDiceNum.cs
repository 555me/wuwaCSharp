using System;
using CSharpScript.Game.Common.Event;

public class RedDotDangoMonopolyDiceNum : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.DangoMonopoly;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateDangoMonopolyNum, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateDangoMonopolyNum, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityDangoMonopolyController.Instance.GetData()?.IsCanUseDice() ?? false;
	}
}
