using UnrealEngine;

namespace CSharpScript.Launcher.Define;

public class LauncherMenuConfig
{
	private const string TableName = "MenuConfig";

	private const string LanguageTableName = "LanguageDefine";

	private const string TableFile = "s.设置系统.xlsx";

	public readonly int FunctionId;

	public readonly int OptionsDefault;

	private LauncherMenuConfig(int functionId, int optionsDefault)
	{
		FunctionId = functionId;
		OptionsDefault = optionsDefault;
	}

	public static string GetTableName()
	{
		return "MenuConfig";
	}

	public static string GetLanguageTableName()
	{
		return "LanguageDefine";
	}

	public static string GetTableFile()
	{
		return "s.设置系统.xlsx";
	}

	public static LauncherMenuConfig Parse(UKuroSqliteResultSet rs)
	{
		int functionId = 0;
		if (!rs.GetInt("FunctionId", ref functionId))
		{
			return null;
		}
		int optionsDefault = 0;
		if (!rs.GetInt("OptionsDefault", ref optionsDefault))
		{
			return null;
		}
		return new LauncherMenuConfig(functionId, optionsDefault);
	}

	public static LaunchLanguageDefineConfig ParseLanguageDefine(UKuroSqliteResultSet rs)
	{
		int languageType = 0;
		if (!rs.GetInt("LanguageType", ref languageType))
		{
			return null;
		}
		bool isShow = false;
		if (!rs.GetBool("IsShow", ref isShow))
		{
			return null;
		}
		return new LaunchLanguageDefineConfig(languageType, isShow);
	}
}
