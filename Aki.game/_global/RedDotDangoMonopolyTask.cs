using System;
using CSharpScript.Game.Common.Event;

public class RedDotDangoMonopolyTask : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.DangoMonopoly;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateDangoMonopolyTask, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateDangoMonopolyTask, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityDangoMonopolyController.Instance.GetData()?.IsRedDotDiceTask() ?? false;
	}
}
