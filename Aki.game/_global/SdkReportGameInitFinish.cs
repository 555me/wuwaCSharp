using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportGameInitFinish : SdkReportData
{
	public SdkReportGameInitFinish(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "Game_Initialize";
		}
		return "";
	}
}
