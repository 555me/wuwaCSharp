using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Launcher;

public class AppLinks : Singleton
{
	private const string APP_LINKS_HOST = "mc.kurogame.com";

	private const string APP_LINKS_HOST_GLOBAL = "wutheringwaves.kurogame.com";

	private bool Initialized;

	private readonly Dictionary<string, Action<string, string>> DeepValueHandleMap = new Dictionary<string, Action<string, string>>();

	private static AppLinks? _instance;

	public static AppLinks Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AppLinks();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (Initialized || !CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform())
		{
			return;
		}
		bool flag = BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform() & flag)
		{
			UKuroLauncherLibrary.IsFirstIntoLauncher();
		}
		else if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk())
		{
			((FMulticastScriptDelegate)UKuroSDKManager.Get().OnActivatedByApplinksDelegate).Clear();
			UKuroSDKManager.Get().OnActivatedByApplinksDelegate.Add((Action<string, string, string>)((string host, string deepValue, string source) =>
			{
				Instance.ReportApplinksActivation(host, deepValue, source);
			}));
			if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
			{
				UKuroSDKManager.CheckApplinksActivation();
			}
			else if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
			{
				UKuroLauncherLibrary.IsFirstIntoLauncher();
			}
			Initialized = true;
		}
	}

	public void Destroy()
	{
		if (Initialized)
		{
			((FMulticastScriptDelegate)UKuroSDKManager.Get().OnActivatedByApplinksDelegate).Clear();
			DeepValueHandleMap.Clear();
			Initialized = false;
		}
	}

	public void ReportApplinksActivation(string host, string deepValue, string source)
	{
		if (host == "mc.kurogame.com" || host == "wutheringwaves.kurogame.com")
		{
			HotPatchLogReport.Instance.ReportAppLinksEvent(deepValue, source);
			if (deepValue != "" && DeepValueHandleMap.ContainsKey(deepValue))
			{
				DeepValueHandleMap[deepValue](deepValue, source);
			}
		}
		LauncherLog.Instance.Info($"Application Activated By AppLinks: {host}, {deepValue}, {source}", default(ReadOnlySpan<(string, object)>));
	}

	public void SetDeepValueHandle(string deepValue, Action<string, string> handle)
	{
		if (DeepValueHandleMap.ContainsKey(deepValue))
		{
			LauncherLog.Instance.Error("Try to set duplicated handle for deepvalue: " + deepValue, default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DeepValueHandleMap[deepValue] = handle;
		}
	}

	public void RemoveDeepValueHandle(string deepValue)
	{
		if (!DeepValueHandleMap.ContainsKey(deepValue))
		{
			LauncherLog.Instance.Error("Can't find handle for deepvalue: " + deepValue, default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DeepValueHandleMap.Remove(deepValue);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AppLinks? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AppLinks()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
