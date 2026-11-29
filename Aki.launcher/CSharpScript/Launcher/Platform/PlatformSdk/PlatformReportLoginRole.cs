namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportLoginRole : PlatformSdkReportBaseData
{
	public string level = "";

	public PlatformReportLoginRole()
	{
		event_id = 60140;
		event_name = "login_role";
	}
}
