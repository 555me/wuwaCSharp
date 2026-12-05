using System.Collections.Generic;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkResourceDownloadStart : SdkReportData
{
	public SdkResourceDownloadStart(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (!IfGlobalSdk)
		{
			return "";
		}
		return "Resource_Download_Start";
	}
}
