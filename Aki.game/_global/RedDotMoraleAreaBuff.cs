using System;
using CSharpScript.Game.Common.Event;

public class RedDotMoraleAreaBuff : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.MoraleBuff;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotUpdateMoraleAreaBuff, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotUpdateMoraleAreaBuff, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MoraleModel.Instance.RedDotAreaBuff();
	}
}
