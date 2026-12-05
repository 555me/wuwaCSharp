using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class RedDotCyberPunkTaskTab : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnCyberPunkTaskRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnCyberPunkTaskRefresh, (Action)EventCheck);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.CommonActivityPage;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int tabIndex)
	{
		return (CyberPunkController.Instance?.GetCurrentActivityData())?.HasCyberPunkTaskRedDot(tabIndex) ?? false;
	}
}
