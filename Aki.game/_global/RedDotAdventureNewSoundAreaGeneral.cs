using System;
using CSharpScript.Game.Common.Event;

public class RedDotAdventureNewSoundAreaGeneral : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.AdventureNewSoundAreaTab;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotNewSoundAreaTabUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotNewSoundAreaTabUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!FunctionModel.Instance.IsOpen(10023))
		{
			return false;
		}
		return AdventureGuideModel.Instance.CheckRedDotAdventureNewSoundAreaTab();
	}
}
