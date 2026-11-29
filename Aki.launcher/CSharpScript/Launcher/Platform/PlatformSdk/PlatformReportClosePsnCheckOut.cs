namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportClosePsnCheckOut : PlatformSdkReportBaseData
{
	public string product_id = "";

	public string goodsId = "";

	public string psnenvlssuer = "";

	public PlatformReportClosePsnCheckOut()
	{
		event_id = 60157;
		event_name = "close_psncheckout";
	}
}
