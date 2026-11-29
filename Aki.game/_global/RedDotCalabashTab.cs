using System;
using CSharpScript.Game.Common.Event;

public class RedDotCalabashTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionCalabash;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.GetCalabashReward, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.RedDotRefreshCalabash, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.CurWorldLevelChange, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.GetCalabashReward, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.RedDotRefreshCalabash, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.CurWorldLevelChange, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CalabashModel.Instance.CheckCanReceiveReward();
	}
}
