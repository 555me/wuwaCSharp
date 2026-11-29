namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportGetEntitlementLabelListSuccess : PlatformSdkReportBaseData
{
	public string channel_goodsid = "";

	public int channel_goodsid_count;

	public PlatformReportGetEntitlementLabelListSuccess()
	{
		event_id = 60154;
		event_name = "get_entitlementlabellist_succ";
	}
}
