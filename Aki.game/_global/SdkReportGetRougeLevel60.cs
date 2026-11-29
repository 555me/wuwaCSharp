using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportGetRougeLevel60 : SdkReportData
{
	public SdkReportGetRougeLevel60(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "rogue_level60";
		}
		return "";
	}
}
