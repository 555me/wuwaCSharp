using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoraleFlagBox : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.Morale;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateMoraleFlagBox, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateMoraleFlagBox, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MoraleModel.Instance.RedDotFlagBox();
	}
}
