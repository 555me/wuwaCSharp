using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class RedDotVersionCheck : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionSetting;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.VersionCheckRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.VersionCheckRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		if (LocalStorage.GetPlayer<string>(ELocalStoragePlayerKey.VersionRedDotMap) != appVersion)
		{
			return ParallelPackageController.Instance.CheckParallelPackageWithCache();
		}
		return false;
	}
}
