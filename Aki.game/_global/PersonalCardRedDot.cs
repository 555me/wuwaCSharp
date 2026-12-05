using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;

public class PersonalCardRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPersonalCardRefreshRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPersonalCardRefreshRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PersonalModel.Instance.GetPersonalCardRedDotState();
	}
}
