namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportUploadPsnBillFail : PlatformSdkReportBaseData
{
	public string psn_scene = "";

	public string psnenvlssuer = "";

	public string code = "";

	public string msg = "";

	public PlatformReportUploadPsnBillFail()
	{
		event_id = 60162;
		event_name = "upload_psnbill_fail";
	}
}
