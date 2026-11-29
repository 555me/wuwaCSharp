#define KURO_PUSH_SDK
using System;
using System.Diagnostics;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchPushSdk;

public class HotPatchPushSdk
{
	public static bool IfCanUsePush()
	{
		return UKuroStaticLibrary.IsModuleLoaded("KuroPushSdk");
	}

	public static void StartPush()
	{
		if (!IfCanUsePush())
		{
			LauncherLog.Instance.Info("不可使用push push 初始化失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string publicValue = BaseConfigController.Instance.GetPublicValue("PushAppId");
		string publicValue2 = BaseConfigController.Instance.GetPublicValue("PushAppKey");
		string publicValue3 = BaseConfigController.Instance.GetPublicValue("PushAppSecret");
		LauncherLog.Instance.Debug("push appId" + publicValue, default(ReadOnlySpan<(string, object)>));
		LauncherLog.Instance.Debug("push appKey" + publicValue2, default(ReadOnlySpan<(string, object)>));
		LauncherLog.Instance.Debug("push appSecret" + publicValue3, default(ReadOnlySpan<(string, object)>));
		UKuroPushSdkStaticLibrary.Init();
		UKuroPushSdkStaticLibrary.RegistRemoteNotification();
		UKuroPushSdkStaticLibrary.StartPushSdk(publicValue, publicValue2, publicValue3);
		UKuroPushSdkStaticLibrary.ResetBudge();
		if (LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.NotFirstTimeOpenPush, defaultValue: false))
		{
			if (LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.CachePushOpenState, defaultValue: false))
			{
				TurnOnPush();
			}
			else
			{
				TurnOffPush();
			}
		}
		else
		{
			TurnOnPush();
			LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.NotFirstTimeOpenPush, value: true);
		}
	}

	public static void SendLocalPush(string title, string desc, string exData)
	{
		if (!IfCanUsePush())
		{
			LauncherLog.Instance.Info("SendLocalPush", default(ReadOnlySpan<(string, object)>));
		}
		UKuroPushSdkStaticLibrary.PushLocalNotification(title, desc, exData);
	}

	[Conditional("KURO_PUSH_SDK")]
	public static void TurnOnPush()
	{
		if (IfCanUsePush())
		{
			UKuroPushSdkStaticLibrary.TurnOnPush();
			LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.CachePushOpenState, value: true);
		}
	}

	[Conditional("KURO_PUSH_SDK")]
	public static void TurnOffPush()
	{
		if (IfCanUsePush())
		{
			UKuroPushSdkStaticLibrary.TurnOffPush();
			LauncherStorageLib.Instance.SetGlobal(ELauncherStorageGlobalKey.CachePushOpenState, value: false);
		}
	}

	public static bool GetPushState()
	{
		if (!IfCanUsePush())
		{
			return false;
		}
		return UKuroPushSdkStaticLibrary.IsPushTurnOn();
	}
}
