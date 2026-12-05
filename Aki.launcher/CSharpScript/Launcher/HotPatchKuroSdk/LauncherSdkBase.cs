using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkBase
{
	private bool SdkFocusState;

	private Action<bool>? FoldStateChangeCallback;

	private Action<bool>? NativeFoldStateChangeCallback;

	public FLoginStruct? CacheLoginData;

	private Action<FLoginStruct>? LoginCallback;

	public string LauncherTraceId = "";

	private bool ifGlobalSdk;

	private const string LAGUSANSBOLD = "LaguSansBold.otf";

	private const string MOTOYTA = "MotoyaAporoStdW5.otf";

	private const string SUITEBOLD = "SUITE-Bold.otf";

	private const string H7GBKHEAVY = "H7GBKHeavy.TTF";

	private const string KANIT = "Kanit-Medium.ttf";

	public void Init()
	{
		LauncherLog.Instance.Info("LauncherSdkBase Init", default(ReadOnlySpan<(string, object)>));
		if (LauncherSdk.canUseSdk())
		{
			BindSdkLoginCallback();
			BindSdkFocusCallback();
			BindSdkExitCallback();
			BindSdkLogoutCallback();
			BindSdkKickCallback();
		}
		ifGlobalSdk = LauncherSdk.IsGlobalSdk();
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("isFoldable", IsFoldableScreen());
			buffer[1] = ("isFolded", IsScreenFolded());
			instance.Info("LauncherSdkBase Init FoldState", buffer);
			BindNativeFoldStateChangeCallback();
		}
	}

	private void RefreshCursor()
	{
		string text = "Aki/Cursor";
		string cursor = UBlueprintPathsLibrary.ProjectContentDir() + "/" + text + "/CursorNor.png";
		SetCursor(cursor);
	}

	public bool GetSdkFocusState()
	{
		return SdkFocusState;
	}

	public bool IsFoldableScreen()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			return UKuroStaticAndroidLibrary.IsFoldableScreen();
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			return UKuroOpenHarmonyLibrary.IsFoldableScreen();
		}
		return false;
	}

	public bool IsScreenFolded()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			return UKuroStaticAndroidLibrary.IsScreenFolded();
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			return UKuroOpenHarmonyLibrary.IsScreenFolded();
		}
		return false;
	}

	public void BindFoldStateChangeCallback(Action<bool> callback)
	{
		FoldStateChangeCallback = callback;
	}

	public void UnbindFoldStateChangeCallback(Action<bool> callback)
	{
		if ((Delegate?)FoldStateChangeCallback == (Delegate?)callback)
		{
			FoldStateChangeCallback = null;
		}
	}

	private void BindNativeFoldStateChangeCallback()
	{
		ClearFoldStateChangeCallback();
		Action<bool> callback = (NativeFoldStateChangeCallback = OnFoldStateChanged);
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			FAndroidFoldStateChangeHandler val = DelegateUtils.ToManualReleaseDelegate<FAndroidFoldStateChangeHandler>((Delegate)callback);
			UKuroStaticAndroidLibrary.AddAndroidFoldStateChangeDelegate(ref val);
		}
		else if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			FOpenHarmonyFoldStateChangeHandler val2 = DelegateUtils.ToManualReleaseDelegate<FOpenHarmonyFoldStateChangeHandler>((Delegate)callback);
			UKuroOpenHarmonyLibrary.AddFoldStateChangeDelegate(ref val2);
		}
	}

	public void ClearFoldStateChangeCallback()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			UKuroStaticAndroidLibrary.ClearAndroidFoldStateChangeDelegate();
		}
		else if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			UKuroOpenHarmonyLibrary.ClearFoldStateChangeDelegate();
		}
		if (NativeFoldStateChangeCallback != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(NativeFoldStateChangeCallback);
			NativeFoldStateChangeCallback = null;
		}
		FoldStateChangeCallback = null;
	}

	private void OnFoldStateChanged(bool isFolded)
	{
		LauncherLog.Instance.Info("LauncherSdkBase OnFoldStateChanged", ("isFolded", (object)isFolded));
		FoldStateChangeCallback?.Invoke(isFolded);
	}

	private void BindSdkFocusCallback()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().GameStateChangeCallBack).Clear();
		UKuroSDKManager.Get().GameStateChangeCallBack.Add((Action<string>)((string result) =>
		{
			string? text = ParseGameWindowStateStatus(result);
			bool flag = false;
			if (text == "0")
			{
				flag = true;
			}
			SdkFocusState = flag;
			LauncherLog.Instance.Info("LauncherSdkBase BindSdkFocusCallback", ("sdkGetFocus", (object)flag));
		}));
	}

	private string? ParseGameWindowStateStatus(string result)
	{
		if (string.IsNullOrWhiteSpace(result))
		{
			return null;
		}
		result = result.Trim();
		if (result.StartsWith('{') || result.StartsWith('['))
		{
			try
			{
				return ParseGameWindowStateStatusJson(result);
			}
			catch (JsonException)
			{
				LauncherLog.Instance.Warn("GameWindowState JSON解析失败", ("result", (object)result));
				return null;
			}
		}
		string[] array = result.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2 && array2[0] == "status")
			{
				return array2[1];
			}
		}
		return null;
	}

	protected virtual string? ParseGameWindowStateStatusJson(string result)
	{
		return JsonSerializer.Deserialize<GameWindowStateData>(result, new JsonSerializerOptions
		{
			IncludeFields = true
		})?.status;
	}

	private void BindSdkExitCallback()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExitDelegate).Clear();
		UKuroSDKManager.Get().ExitDelegate.Add((Action)(() =>
		{
			LauncherLog.Instance.Info("LauncherSdkBase BindSdkExitCallback", default(ReadOnlySpan<(string, object)>));
			KuroApplication.ExitWithReason(isForce: false, "SDK");
		}));
	}

	private void BindSdkKickCallback()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().KickDelegate).Clear();
		UKuroSDKManager.Get().KickDelegate.Add((Action)(() =>
		{
			LauncherLog.Instance.Info("LauncherSdkBase BindSdkKickCallback", default(ReadOnlySpan<(string, object)>));
			ClearCacheLoginData();
		}));
	}

	private void BindSdkLogoutCallback()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().LogoutDelegate).Clear();
		UKuroSDKManager.Get().LogoutDelegate.Add((Action)(() =>
		{
			LauncherLog.Instance.Info("LauncherSdkBase BindSdkLogoutCallback", default(ReadOnlySpan<(string, object)>));
			ClearCacheLoginData();
		}));
	}

	private void BindSdkLoginCallback()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().LoginDelegate).Clear();
		UKuroSDKManager.Get().LoginDelegate.Add((Action<FLoginStruct>)((FLoginStruct loginInfo) =>
		{
			if ((UnrealScriptStructProxy)(object)loginInfo != (UnrealScriptStructProxy)null)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("state", loginInfo.LoginCode);
				buffer[1] = ("name", loginInfo.UserName);
				buffer[2] = ("uid", loginInfo.Uid);
				instance.Info("收到登录回调", buffer);
				CacheLoginData = loginInfo;
				if (loginInfo.LoginCode >= 1)
				{
					HotPatchLogReport.Instance.StartupUserId = loginInfo.Uid;
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.SdkLoginSuccess);
				}
				LoginCallback?.Invoke(loginInfo);
			}
		}));
	}

	public void Login(Action<FLoginStruct> callback)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		RefreshCursor();
		if (string.IsNullOrEmpty(LauncherTraceId))
		{
			LauncherTraceId = Launch.StartupTraceId;
		}
		LoginCallback = callback;
		if (LauncherSdk.canUseSdk())
		{
			SetFont();
			HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.SdkLoginStart);
			UKuroSDKEventType val = (UKuroSDKEventType)0;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
		}
	}

	public void SetCursor(string path)
	{
		UKuroSDKManager.SetCursor(path);
	}

	public void Logout()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (LauncherSdk.canUseSdk())
		{
			LauncherLog.Instance.Info("HotFixView SDKLogOut", default(ReadOnlySpan<(string, object)>));
			ClearCacheLoginData();
			UKuroSDKEventType val = (UKuroSDKEventType)6;
			UKuroSDKManager.KuroSDKEvent(ref val, "");
		}
	}

	public void ClearCacheLoginData()
	{
		LauncherLog.Instance.Info("LauncherSdkBase ClearCacheLoginData", default(ReadOnlySpan<(string, object)>));
		CacheLoginData = null;
	}

	public virtual string GetChannelId()
	{
		return "";
	}

	public virtual void OpenUrl(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier = "Default")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (LauncherSdk.canUseSdk())
		{
			string sdkOpenUrlWndInfo = GetSdkOpenUrlWndInfo(title, url);
			UKuroSDKEventType val = (UKuroSDKEventType)9;
			UKuroSDKManager.KuroSDKEvent(ref val, sdkOpenUrlWndInfo ?? "");
		}
	}

	protected virtual string GetPlatformFontStr()
	{
		return "";
	}

	public void SetFont()
	{
		if (LauncherSdk.canUseSdk())
		{
			string platformFontStr = GetPlatformFontStr();
			if (platformFontStr != "")
			{
				LauncherLog.Instance.Info("LauncherSdkBase SetFont", ("fontStr", (object)platformFontStr));
				UKuroSDKManager.SetFont(platformFontStr);
			}
		}
	}

	private string GetFontAsset()
	{
		return (LauncherLanguageLib.Instance.GetPackageLanguage() ?? "") switch
		{
			"en" => "LaguSansBold.otf", 
			"ja" => "MotoyaAporoStdW5.otf", 
			"ko" => "SUITE-Bold.otf", 
			"ru" => "LaguSansBold.otf", 
			"de" => "LaguSansBold.otf", 
			"es" => "LaguSansBold.otf", 
			"pt" => "LaguSansBold.otf", 
			"id" => "LaguSansBold.otf", 
			"fr" => "LaguSansBold.otf", 
			"vi" => "LaguSansBold.otf", 
			"th" => "Kanit-Medium.ttf", 
			_ => "H7GBKHeavy.TTF", 
		};
	}

	public string GetCurrentFontName()
	{
		return GetFontAsset() switch
		{
			"LaguSansBold.otf" => "Lagu Sans", 
			"H7GBKHeavy.TTF" => "文鼎方新书H7GBK_H", 
			"MotoyaAporoStdW5.otf" => "Motoya Aporo Std W5", 
			"SUITE-Bold.otf" => "SUITE", 
			"Kanit-Medium.ttf" => "Kanit Medium", 
			_ => "文鼎方新书H7GBK_H", 
		};
	}

	public string GetDeviceFontAsset()
	{
		string fontAsset = GetFontAsset();
		return GetFontPlatformName(fontAsset);
	}

	private string GetFontPlatformName(string source)
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform())
		{
			return source switch
			{
				"LaguSansBold.otf" => "LaguSans-Bold.otf", 
				"H7GBKHeavy.TTF" => "ARFangXinShuH7GBK-Heavy.TTF", 
				"MotoyaAporoStdW5.otf" => "MotoyaAporoStd-W5.otf", 
				"SUITE-Bold.otf" => "SUITE-Bold.otf", 
				"Kanit-Medium.ttf" => "Kanit-Medium.ttf", 
				_ => source, 
			};
		}
		return source;
	}

	public virtual void CloseWebView(string reason)
	{
		LauncherLog.Instance.Info("LauncherSdkBase CloseWebView", ("reason", (object)reason));
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().CloseWebView();
		}
		else if (LauncherSdk.canUseSdk())
		{
			UKuroSDKManager.CloseWebView("Default");
		}
	}

	protected string? GetSdkOpenUrlWndInfo(string title, string url)
	{
		return JsonSerializer.Serialize(new Dictionary<string, string>
		{
			{ "title", title },
			{ "url", url }
		});
	}

	protected bool IsValidJsonStr(string jsonStr)
	{
		try
		{
			JsonDocument.Parse(jsonStr);
			return true;
		}
		catch
		{
			LauncherLog.Instance.Warn("待解析的字符串不合法", ("", (object)jsonStr));
			return false;
		}
	}

	public void ReportChannelEvent(HotPatchLog eventData)
	{
		if (LauncherSdk.canUseSdk())
		{
			UKuroSDKManager.UpdateChannelEvent(JsonSerializer.Serialize(eventData, new JsonSerializerOptions
			{
				IncludeFields = true,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			}));
		}
	}

	public void ReportMarketingEvent(SdkReportData eventData)
	{
		if (LauncherSdk.canUseSdk())
		{
			UKuroSDKManager.LogMarketingEvent(eventData.GetReportString());
		}
	}

	public void AdditionReportForSdk(HotPatchLog hotPatchLog, SdkReportData sdkReportData)
	{
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform())
		{
			ReportChannelEvent(hotPatchLog);
			if (ifGlobalSdk)
			{
				ReportMarketingEvent(sdkReportData);
			}
		}
	}
}
