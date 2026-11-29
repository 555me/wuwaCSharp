using UnrealEngine;

namespace CSharpScript.Launcher.Define;

public class LauncherServerLimitConfig
{
	private const string TableName = "ServerLimit";

	public string CountryCodes { get; private set; }

	public LauncherServerLimitConfig(string countryCodes)
	{
		CountryCodes = countryCodes;
	}

	public static string GetTableName()
	{
		return "ServerLimit";
	}

	public static LauncherServerLimitConfig Parse(UKuroSqliteResultSet rs)
	{
		string countryCodes = null;
		if (!rs.GetString("CountryCodes", ref countryCodes))
		{
			return null;
		}
		return new LauncherServerLimitConfig(countryCodes);
	}
}
