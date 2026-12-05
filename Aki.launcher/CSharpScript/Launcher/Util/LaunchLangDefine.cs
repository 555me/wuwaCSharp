namespace CSharpScript.Launcher.Util;

public class LaunchLangDefine
{
	public readonly int LanguageType;

	public readonly string LanguageCode;

	public readonly string AudioCode;

	public LaunchLangDefine(int languageType, string languageCode, string audioCode)
	{
		LanguageType = languageType;
		LanguageCode = languageCode;
		AudioCode = audioCode;
	}
}
