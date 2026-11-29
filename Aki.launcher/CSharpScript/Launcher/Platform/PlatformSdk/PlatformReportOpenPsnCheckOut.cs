namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportOpenPsnCheckOut : PlatformSdkReportBaseData
{
	public string product_id = "";

	public string goodsId = "";

	public string psnenvlssuer = "";

	public PlatformReportOpenPsnCheckOut()
	{
		event_id = 60156;
		event_name = "open_psncheckout";
	}
}
