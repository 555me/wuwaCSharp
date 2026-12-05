using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportClickEnterGame : SdkReportData
{
	public SdkReportClickEnterGame(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "click_entergame";
		}
		return "event_2";
	}
}
