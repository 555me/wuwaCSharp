using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class RedDotSpringManorBrochureReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnBrochureBookItemStateUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnBrochureBookItemStateUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.SpringManorFunctionOpenNotify, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return SpringManorModel.Instance.CheckBookItemRedDot(EBrochureType.Brochure);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.SpringManorGameEntrance;
	}
}
