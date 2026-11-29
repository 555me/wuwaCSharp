namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportUploadPsnBill : PlatformSdkReportBaseData
{
	public string psn_scene = "";

	public PlatformReportUploadPsnBill()
	{
		event_id = 60160;
		event_name = "upload_psnbill";
	}
}
