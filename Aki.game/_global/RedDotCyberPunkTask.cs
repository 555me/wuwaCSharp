using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class RedDotCyberPunkTask : RedDotBase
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

	protected override bool OnCheck(int uId = 0)
	{
		CyberPunkData cyberPunkData = CyberPunkController.Instance?.GetCurrentActivityData();
		if (cyberPunkData == null)
		{
			return false;
		}
		if (uId > 0)
		{
			return cyberPunkData.GetTaskDataById(uId)?.IsFinished() ?? false;
		}
		return cyberPunkData.GetClaimableTaskIds().Count > 0;
	}
}
