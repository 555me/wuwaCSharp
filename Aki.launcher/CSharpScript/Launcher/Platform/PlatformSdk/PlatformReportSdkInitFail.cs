namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportSdkInitFail : PlatformSdkReportBaseData
{
	public string code = "";

	public PlatformReportSdkInitFail()
	{
		event_id = 60110;
		event_name = "krsdk_init_fail";
	}
}
