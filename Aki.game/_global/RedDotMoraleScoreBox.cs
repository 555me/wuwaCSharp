using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoraleScoreBox : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.Morale;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateMoraleScoreBox, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateMoraleScoreBox, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MoraleModel.Instance.RedDotScoreBox();
	}
}
