namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportTerminateGame : PlatformSdkReportBaseData
{
	public PlatformReportTerminateGame()
	{
		event_id = 60101;
		event_name = "game_terminate";
	}
}
