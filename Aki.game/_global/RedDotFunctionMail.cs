using System;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionMail : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewResonanceButton;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.SwitchUnfinishedFlag, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.AddingNewMail, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.SwitchUnfinishedFlag, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.AddingNewMail, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MailModel.Instance.GetRedDotCouldLightOn();
	}
}
