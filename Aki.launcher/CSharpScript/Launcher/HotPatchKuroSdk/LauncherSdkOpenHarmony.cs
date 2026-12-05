using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkOpenHarmony : LauncherSdkBase
{
	protected override string? ParseGameWindowStateStatusJson(string result)
	{
		return JsonSerializer.Deserialize<OpenHarmonyGameWindowStateData>(result, new JsonSerializerOptions
		{
			IncludeFields = true,
			NumberHandling = JsonNumberHandling.AllowReadingFromString
		})?.status?.ToString();
	}

	public override void CloseWebView(string reason)
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			base.CloseWebView(reason);
			return;
		}
		LauncherLog.Instance.Info("LauncherSdkOpenHarmony CloseWebView", ("reason", (object)reason));
		if (LauncherSdk.canUseSdk())
		{
			UKuroSDKManager.CloseWebView(JsonSerializer.Serialize(new Dictionary<string, string> { { "identifier", "Default" } }));
		}
	}

	public override void OpenUrl(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier = "Default")
	{
		string text = JsonSerializer.Serialize(new Dictionary<string, object>
		{
			{ "title", title },
			{ "url", url },
			{ "transparent", transparent },
			{ "webAccelerated", webAccelerated },
			{ "isLandscape", isLandscape },
			{ "identifier", identifier },
			{ "refreshButtonShowed", true },
			{ "transparentCloseButtonAlwaysShowed", false },
			{ "showInDialog", true }
		});
		UKuroSDKManager.OpenWebView(url, title, isLandscape, transparent, webAccelerated, identifier, text);
	}

	protected override string GetPlatformFontStr()
	{
		string value = "Font/" + GetDeviceFontAsset();
		string currentFontName = GetCurrentFontName();
		Dictionary<string, string> value2 = new Dictionary<string, string>
		{
			{ "fontPath", value },
			{ "fontName", currentFontName }
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(value2, options);
	}

	public override string GetChannelId()
	{
		string sdkParams = UKuroSDKManager.GetSdkParams("");
		if (!IsValidJsonStr(sdkParams))
		{
			return "";
		}
		return JsonSerializer.Deserialize<UserInfo>(sdkParams, new JsonSerializerOptions
		{
			IncludeFields = true
		})?.channelId ?? "";
	}
}
