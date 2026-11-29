using System.Collections.Generic;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkResourceDownloadEnd : SdkReportData
{
	public SdkResourceDownloadEnd(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (!IfGlobalSdk)
		{
			return "";
		}
		return "Resource_Download_End";
	}
}
