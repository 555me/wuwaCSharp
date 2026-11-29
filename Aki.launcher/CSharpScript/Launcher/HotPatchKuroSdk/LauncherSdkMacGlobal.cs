using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkMacGlobal : LauncherSdkBase
{
	public override void OpenUrl(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier = "Default")
	{
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, identifier, "");
	}

	protected override string GetPlatformFontStr()
	{
		return GetDeviceFontAsset();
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
