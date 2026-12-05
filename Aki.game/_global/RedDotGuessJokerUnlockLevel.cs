using System;
using CSharpScript.Game.Common.Event;

public class RedDotGuessJokerUnlockLevel : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnGuessJokerRedDotNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnGuessJokerRedDotNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return GuessJokerGamePlayModel.Instance.CheckRedDot();
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.SpringManorGameEntrance;
	}
}
