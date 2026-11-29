using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportPay : SdkReportData
{
	public SdkReportPay(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "";
		}
		return "event_4";
	}
}
