using System;
using CSharpScript.Game.Common.Event;

public class RedDotDrinksUnlockLevel : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnDrinksUnlockClickedNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnDrinksUnlockClickedNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return DrinksModel.Instance.CheckRedDot();
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.SpringManorGameEntrance;
	}
}
