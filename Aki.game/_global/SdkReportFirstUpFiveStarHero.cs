using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportFirstUpFiveStarHero : SdkReportData
{
	public SdkReportFirstUpFiveStarHero(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "first_up_5star_hero";
		}
		return "";
	}
}
