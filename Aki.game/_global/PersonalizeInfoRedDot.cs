using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;

public class PersonalizeInfoRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPersonalCardRefreshRedDot, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnPlayerTitleRefreshRedDot, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnBirthChange, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPersonalCardRefreshRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleRefreshRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnBirthChange, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (!PersonalModel.Instance.GetPersonalCardRedDotState() && !PersonalModel.Instance.GetPersonalTitleRedDotState())
		{
			return BirthdayModel.Instance.GetBirthdayRedDotState();
		}
		return true;
	}
}
