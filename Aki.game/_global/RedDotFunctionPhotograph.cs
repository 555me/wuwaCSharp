using System;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionPhotograph : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotFilter, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotFilter, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
