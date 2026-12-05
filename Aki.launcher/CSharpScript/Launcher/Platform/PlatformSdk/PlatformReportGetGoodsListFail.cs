namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportGetGoodsListFail : PlatformSdkReportBaseData
{
	public string code = "";

	public string msg = "";

	public PlatformReportGetGoodsListFail()
	{
		event_id = 60152;
		event_name = "get_goodsidlist_fail";
	}
}
