using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportFirstNormalFiveStarHero : SdkReportData
{
	public SdkReportFirstNormalFiveStarHero(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "first_normal_5star_hero";
		}
		return "";
	}
}
