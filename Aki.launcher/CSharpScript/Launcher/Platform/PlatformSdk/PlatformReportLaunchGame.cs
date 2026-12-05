namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportLaunchGame : PlatformSdkReportBaseData
{
	public PlatformReportLaunchGame()
	{
		event_id = 60100;
		event_name = "game_launch";
	}
}
