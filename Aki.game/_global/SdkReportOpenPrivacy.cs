using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportOpenPrivacy : SdkReportData
{
	public SdkReportOpenPrivacy(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "Game_Privacy";
		}
		return "";
	}
}
