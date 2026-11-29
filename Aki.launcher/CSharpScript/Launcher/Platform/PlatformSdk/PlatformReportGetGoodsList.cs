namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportGetGoodsList : PlatformSdkReportBaseData
{
	public string goodsid = "";

	public int goodsid_count;

	public PlatformReportGetGoodsList()
	{
		event_id = 60150;
		event_name = "get_goodsidlist";
	}
}
