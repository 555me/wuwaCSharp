using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportCreateRole : SdkReportData
{
	public SdkReportCreateRole(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "Completed_Registration";
		}
		return "event_1";
	}

	protected override string GetEventDataJson()
	{
		if (base.IfGlobalSdk)
		{
			base.EventData = new Dictionary<string, string>();
			base.EventData["eventId"] = "101104";
			return ((SdkReportData)this).GetEventDataJson();
		}
		base.EventData = new Dictionary<string, string>();
		base.EventData["param1"] = "101104";
		return ((SdkReportData)this).GetEventDataJson();
	}
}
