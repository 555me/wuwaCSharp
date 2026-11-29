using System.Collections.Generic;
using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkAndroid : LauncherSdkBase
{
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
		string deviceFontAsset = GetDeviceFontAsset();
		return JsonSerializer.Serialize(new Dictionary<string, string>
		{
			{ "fontType", "1" },
			{ "fontPath", deviceFontAsset }
		});
	}

	public override string GetChannelId()
	{
		string[] array = UKuroSDKManager.GetSdkParams("").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length == 2 && array2[0] == "channelId")
			{
				return array2[1];
			}
		}
		return "";
	}
}
