namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportSdkOffLine : PlatformSdkReportBaseData
{
	public string offline_type = "";

	public PlatformReportSdkOffLine()
	{
		event_id = 60142;
		event_name = "sdkaccount_offline";
	}
}
