namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportGetGoodsListSuccess : PlatformSdkReportBaseData
{
	public string channel_goodsid = "";

	public int channel_goodsid_count;

	public PlatformReportGetGoodsListSuccess()
	{
		event_id = 60151;
		event_name = "get_goodsidlist_succ";
	}
}
