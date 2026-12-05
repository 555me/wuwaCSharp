using System;
using UnrealEngine;

namespace CSharpScript.Core.Config;

public class ConnectDbObject : IStaticVariableResetter
{
	private static string? ProjectContentDir;

	private int HandleIdInternal;

	public int HandleId => HandleIdInternal;

	static ConnectDbObject()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static string GetProjectContentDir()
	{
		if (string.IsNullOrEmpty(ProjectContentDir))
		{
			ProjectContentDir = UBlueprintPathsLibrary.ProjectContentDir();
		}
		return ProjectContentDir;
	}

	private int CreateDbConnection(string dbPath, string command)
	{
		int num = ConfigStatementLibSync.CreateStatement(dbPath, command);
		switch (num)
		{
		case -1:
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "找不到Db连接", ("path", (object)dbPath));
			break;
		case -2:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", dbPath);
			buffer[1] = ("command", command);
			instance.Error((ELogModule)14, (ELogAuthor)10, "创建语句失败", buffer);
			break;
		}
		}
		return num;
	}

	public void DisConnectStatement()
	{
		if (HandleIdInternal > 0)
		{
			UKuroPrepareStatementLib.CloseConnection(HandleIdInternal);
		}
	}

	public void ConnectStatement(CommonDbData dbData)
	{
		if (!string.IsNullOrEmpty(dbData.Culture))
		{
			string dbPath = $"{GetProjectContentDir()}Aki/ConfigDB/{dbData.Culture}/{dbData.DbName}";
			HandleIdInternal = CreateDbConnection(dbPath, dbData.Command);
		}
		else
		{
			string dbPath2 = GetProjectContentDir() + "Aki/ConfigDB/" + dbData.DbName;
			HandleIdInternal = CreateDbConnection(dbPath2, dbData.Command);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ProjectContentDir = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ProjectContentDir = null;
	}
}
