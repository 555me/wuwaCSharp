using UnrealEngine;

namespace CSharpScript.Core.Config;

public static class ConfigStatementLibSync
{
	private const bool USE_CROSS_LANGUAGE_DB_CONNECT = true;

	public static int CreateStatement(string dbPath, string command)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FName val = new FName(dbPath);
		return UKuroPrepareStatementLib.GetOrCreateStatement(ref val, command);
	}

	public static void CloseAllConnection()
	{
		UKuroPrepareStatementLib.CloseAllConnection();
	}
}
