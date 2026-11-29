namespace CSharpScript.Launcher.Define;

public class LaunchLanguageDefineConfig
{
	public int LanguageType { get; }

	public bool IsShow { get; }

	public LaunchLanguageDefineConfig(int languageType, bool isShow)
	{
		LanguageType = languageType;
		IsShow = isShow;
	}
}
