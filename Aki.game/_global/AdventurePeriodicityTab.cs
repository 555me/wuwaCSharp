using System;
using CSharpScript.Game.Common.Event;

public class AdventurePeriodicityTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionAdventure;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotAdventureManualUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotAdventurePeriodicityTabUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotAdventureManualUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotAdventurePeriodicityTabUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(10023))
		{
			return false;
		}
		return AdventureGuideModel.Instance.CheckRedDotPeriodicityTab();
	}
}
