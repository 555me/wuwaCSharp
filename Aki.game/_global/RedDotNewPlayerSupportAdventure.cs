using System;
using CSharpScript.Game.Common.Event;

public class RedDotNewPlayerSupportAdventure : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ActivityNewPlayerSupportController.Instance.ActivityData?.IsAdventureEntranceRedDot() ?? false;
	}
}
