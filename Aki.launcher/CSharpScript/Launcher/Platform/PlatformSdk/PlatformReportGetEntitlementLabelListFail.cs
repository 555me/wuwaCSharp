namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportGetEntitlementLabelListFail : PlatformSdkReportBaseData
{
	public string code = "";

	public string msg = "";

	public PlatformReportGetEntitlementLabelListFail()
	{
		event_id = 60155;
		event_name = "get_entitlementlabellist_fail";
	}
}
