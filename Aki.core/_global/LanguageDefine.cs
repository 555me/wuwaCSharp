public class LanguageDefine
{
	public int LanguageType { get; }

	public string LanguageCode { get; }

	public string AudioCode { get; }

	public LanguageDefine(int languageType, string languageCode, string audioCode)
	{
		LanguageType = languageType;
		LanguageCode = languageCode;
		AudioCode = audioCode;
	}
}
