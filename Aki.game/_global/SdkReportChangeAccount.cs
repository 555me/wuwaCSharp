using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;

public class SdkReportChangeAccount : SdkReportData
{
	public SdkReportChangeAccount(Dictionary<string, string>? eventData)
		: base(eventData)
	{
	}

	public override string GetEventName()
	{
		if (base.IfGlobalSdk)
		{
			return "Change_account";
		}
		return "";
	}
}
