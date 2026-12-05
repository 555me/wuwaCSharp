using System.Collections.Generic;
using System.Text.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdkCloud : LauncherSdkBase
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
			{ "identifier", identifier }
		});
		UKuroCloudGameWrapper.SendDataToPipeBinaryWithKey("OpenWebView", text);
	}
}
