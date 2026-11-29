namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportLoginWindow : PlatformSdkReportBaseData
{
	public string login_way = "23";

	public PlatformReportLoginWindow()
	{
		event_id = 60125;
		event_name = "login_window";
	}
}
