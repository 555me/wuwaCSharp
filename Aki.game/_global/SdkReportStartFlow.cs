using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportStartFlow : SdkReportData
{
	public int FlowId;

	public SdkReportStartFlow(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "Anime_end";
		}
		return "";
	}

	public static bool IfNeedReport(int flowId, int stateId)
	{
		if (flowId == 1 && stateId == 1)
		{
			return true;
		}
		return false;
	}

	protected override string GetEventDataJson()
	{
		base.EventData = new Dictionary<string, string>();
		base.EventData["eventId"] = "123000";
		base.EventData["FlowId"] = FlowId.ToString();
		return ((SdkReportData)this).GetEventDataJson();
	}
}
