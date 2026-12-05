using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class RedDotCyberPunkBoss : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnCyberPunkItemUnLock, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnCyberPunkItemUnLock, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.CommonActivityPage;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		CyberPunkData cyberPunkData = CyberPunkController.Instance?.GetCurrentActivityData();
		if (cyberPunkData == null)
		{
			return false;
		}
		if (!cyberPunkData.IsFunctionUnlocked(5))
		{
			return false;
		}
		return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.CyberPunkBossEntranceFirstClicked, defaultValue: false);
	}
}
