namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformReportLoginFail : PlatformSdkReportBaseData
{
	public string code = "";

	public string msg = "";

	public int account_type;

	public PlatformReportLoginFail()
	{
		event_id = 60133;
		event_name = "login_fail";
	}

	public static PlatformReportLoginFail Create(bool mailLogin, string code, string msg)
	{
		return new PlatformReportLoginFail
		{
			account_type = (mailLogin ? 23 : 22),
			code = code,
			msg = msg
		};
	}
}
