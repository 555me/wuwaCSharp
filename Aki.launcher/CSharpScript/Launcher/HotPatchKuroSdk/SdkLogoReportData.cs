using System.Collections.Generic;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkLogoReportData : SdkReportData
{
	public SdkLogoReportData(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (!IfGlobalSdk)
		{
			return "";
		}
		return "Logo";
	}
}
