namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportLoginSuccess : PlatformSdkReportBaseData
{
	public int account_type;

	public int isregister;

	public PlatformReportLoginSuccess()
	{
		event_id = 60132;
		event_name = "login_succ";
	}

	public static PlatformReportLoginSuccess Create(bool mailLogin, bool isregister)
	{
		return new PlatformReportLoginSuccess
		{
			account_type = (mailLogin ? 23 : 22),
			isregister = (isregister ? 1 : 0)
		};
	}
}
