using System;
using CSharpScript.Game.Common.Event;

public class RedDotInviteNewbie : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.InviteNewbieEntered, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.InviteNewbieEntered, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InviteNewbieModel.Instance.HasRedDot;
	}
}
