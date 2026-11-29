using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

namespace CSharpScript.Launcher;

public class SdkGameLoadComplete : SdkReportData
{
	public SdkGameLoadComplete(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (IfGlobalSdk)
		{
			return "game_load_complete";
		}
		return "";
	}
}
