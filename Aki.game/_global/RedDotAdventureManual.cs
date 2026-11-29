using System;
using CSharpScript.Game.Common.Event;

public class RedDotAdventureManual : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionAdventure;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotAdventureManualUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotSilentFirstAward, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotAdventureManualUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotSilentFirstAward, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(10023))
		{
			return false;
		}
		return AdventureGuideController.Instance.CheckCanGetTaskAward();
	}
}
