namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportFirstGetDid : PlatformSdkReportBaseData
{
	public string first_check_id = "";

	public PlatformReportFirstGetDid()
	{
		event_id = 60106;
		event_name = "first_did";
	}
}
