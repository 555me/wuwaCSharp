using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;

public class PersonalImageBookRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPersonalTipStateSet, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPersonalTipStateSet, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PersonalModel.Instance.CheckCanShowPersonalTip();
	}
}
