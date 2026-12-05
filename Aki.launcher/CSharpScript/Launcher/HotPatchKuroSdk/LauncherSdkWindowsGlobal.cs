using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkWindowsGlobal : LauncherSdkBase
{
	public override void OpenUrl(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier = "Default")
	{
		bool flag = false;
		if (transparent)
		{
			flag = true;
		}
		string text = JsonSerializer.Serialize(new Dictionary<string, object>
		{
			{ "title", title },
			{ "url", url },
			{ "transparent", transparent },
			{ "titleBar", flag },
			{ "webAccelerated", webAccelerated },
			{ "identifier", identifier },
			{ "innerbrowser", true }
		});
		UKuroSDKManager.OpenWebView(url, title, isLandscape, transparent, webAccelerated, identifier, text);
	}

	protected override string GetPlatformFontStr()
	{
		string currentFontName = GetCurrentFontName();
		string value = UBlueprintPathsLibrary.RootDir() + "Client/Binaries/Win64/ThirdParty/KrPcSdk_Global/" + GetDeviceFontAsset();
		Dictionary<string, string> value2 = new Dictionary<string, string>
		{
			{ "name", currentFontName },
			{ "path", value }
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
