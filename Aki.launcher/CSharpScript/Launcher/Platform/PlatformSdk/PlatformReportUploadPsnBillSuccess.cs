namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportUploadPsnBillSuccess : PlatformSdkReportBaseData
{
	public string psn_scene = "";

	public string psnenvlssuer = "";

	public PlatformReportUploadPsnBillSuccess()
	{
		event_id = 60161;
		event_name = "upload_psnbill_succ";
	}
}
