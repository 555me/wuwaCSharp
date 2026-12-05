using System;
using CSharpScript.Game.Common.Event;

public class PersonalBirthdayRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BirthdayModel.Instance.GetBirthdayRedDotState();
	}
}
