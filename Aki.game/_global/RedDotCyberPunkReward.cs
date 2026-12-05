using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class RedDotCyberPunkReward : RedDotBase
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

	protected override bool OnCheck(int uId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		CyberPunkData cyberPunkData = CyberPunkController.Instance?.GetCurrentActivityData();
		if (cyberPunkData == null)
		{
			return false;
		}
		return (int)cyberPunkData.GetCyberPunkTaskSliderData().Status == 1;
	}
}
