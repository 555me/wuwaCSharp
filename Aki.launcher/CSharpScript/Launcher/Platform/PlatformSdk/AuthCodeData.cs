namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class AuthCodeData
{
	public readonly string AuthCode;

	public readonly int IssuerId;

	public AuthCodeData(string authCode, int issuerId)
	{
		AuthCode = authCode;
		IssuerId = issuerId;
	}
}
