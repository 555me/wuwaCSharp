using System.Collections.Generic;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkCheckVersionFail : SdkReportData
{
	public SdkCheckVersionFail(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (!IfGlobalSdk)
		{
			return "";
		}
		return "Version_Checking_Fail";
	}
}
