using System.Collections.Generic;
using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkXboxGlobal : LauncherSdkBase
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
}
