using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.Define;

public class LauncherConfigLib : Singleton
{
	private string BaseDir = "";

	private DbInfo MenuConfigDbInfo;

	private DbInfo ServerLimitConfigDbInfo;

	private DbInfo DownLoadDbInfo;

	private readonly Dictionary<string, string> HotPatchTextMap = new Dictionary<string, string>();

	private bool IsInit;

	private const string DB = "lang_hot_patch.db";

	private const string TABLE = "HotPatchText";

	private static LauncherConfigLib? _instance;

	public static LauncherConfigLib Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherConfigLib();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		if (IsInit)
		{
			return;
		}
		IsInit = true;
		string text = KuroApplication.ProjectContentDir();
		BaseDir = text + "Aki/ConfigDB/";
		string tableName = LauncherMenuConfig.GetTableName();
		string tableName2 = LauncherServerLimitConfig.GetTableName();
		string tableName3 = LauncherDownLoadConfig.GetTableName();
		int num = 0;
		TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(text + "Aki/ConfigDB/aki_base.csv");
		for (int i = 1; i < val.Num(); i++)
		{
			string[] array = val.Get(i).Split(',');
			if (array.Length > 2)
			{
				if (MenuConfigDbInfo == null && array[0] == tableName)
				{
					MenuConfigDbInfo = new DbInfo(BaseDir + array[1], array[2]);
					num++;
				}
				if (ServerLimitConfigDbInfo == null && array[0] == tableName2)
				{
					ServerLimitConfigDbInfo = new DbInfo(BaseDir + array[1], array[2]);
					num++;
				}
				if (DownLoadDbInfo == null && array[0] == tableName3)
				{
					DownLoadDbInfo = new DbInfo(BaseDir + array[1], array[2]);
					num++;
				}
				if (num >= 3)
				{
					break;
				}
			}
		}
	}

	public LauncherMenuConfig GetMenuConfigByFunctionId(int functionId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		string text = $"SELECT * FROM `{LauncherMenuConfig.GetTableName()}` WHERE FunctionId={functionId}";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(MenuConfigDbInfo.ConfigDbPath, text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询LauncherMenuConfig失败", ("functionId", (object)functionId));
				return null;
			}
			return LauncherMenuConfig.Parse(val);
		}
		finally
		{
			val.Release();
		}
	}

	public LaunchGameSettingMenuConfig GetGameSettingsMenuConfigByFunctionId(int functionId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		string text = $"SELECT * FROM `{LaunchGameSettingMenuConfig.GetTableName()}` WHERE FunctionId={functionId}";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(MenuConfigDbInfo.ConfigDbPath, text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询LauncherMenuConfig失败", ("functionId", (object)functionId));
				return null;
			}
			return LaunchGameSettingMenuConfig.Parse(val);
		}
		finally
		{
			val.Release();
		}
	}

	public LauncherServerLimitConfig GetServerLimitConfig(string regionId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		string text = "SELECT * FROM `" + LauncherServerLimitConfig.GetTableName() + "` WHERE Id=" + regionId;
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(ServerLimitConfigDbInfo.ConfigDbPath, text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询LauncherServerLimitConfig失败", ("regionId", (object)regionId));
				return null;
			}
			return LauncherServerLimitConfig.Parse(val);
		}
		finally
		{
			val.Release();
		}
	}

	public bool IsLanguageValid(string languageCode)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		string text = $"SELECT * FROM `{LauncherMenuConfig.GetLanguageTableName()}` WHERE LanguageCode='{languageCode}'";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(MenuConfigDbInfo.ConfigDbPath, text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询LanguageDefine失败", ("languageCode", (object)languageCode));
				return false;
			}
			LaunchLanguageDefineConfig launchLanguageDefineConfig = LauncherMenuConfig.ParseLanguageDefine(val);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("languageCode", languageCode);
			buffer[1] = ("config", launchLanguageDefineConfig);
			instance.Info("读取到的多语言配置", buffer);
			return launchLanguageDefineConfig?.IsShow ?? false;
		}
		finally
		{
			val.Release();
		}
	}

	public string? GetHotPatchText(string id)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		string value = null;
		if (HotPatchTextMap.TryGetValue(id, out value))
		{
			return value;
		}
		string text = $"SELECT * FROM `{"HotPatchText"}` WHERE Id=\"{id}\"";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(GetTextDbPath("lang_hot_patch.db"), text, val) || !val.HasValue())
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("textId", id);
				buffer[1] = ("DB", GetTextDbPath("lang_hot_patch.db"));
				buffer[2] = ("command", text);
				instance.Error("查询HotPatchText多语言表失败", buffer);
				return null;
			}
			if (!val.GetString("Content", ref value))
			{
				LauncherLog.Instance.Error("获取HotPatchText多语言数据字段失败，没有Content字段", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			HotPatchTextMap[id] = value;
			return value;
		}
		finally
		{
			val.Release();
		}
	}

	private string GetTextDbPath(string dbName, string culture = null)
	{
		string text = ((!string.IsNullOrEmpty(culture)) ? culture : LauncherLanguageLib.Instance.GetPackageLanguage()) + "/" + dbName;
		return BaseDir + text;
	}

	public LauncherDownLoadConfig GetDownLoadTabConfig(string regionId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		string text = "SELECT * FROM `" + LauncherDownLoadConfig.GetTableName() + "` WHERE Id=" + regionId;
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(DownLoadDbInfo.ConfigDbPath, text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询LauncherDownLoadConfig失败", ("regionId", (object)regionId));
				return null;
			}
			LauncherDownLoadConfig launcherDownLoadConfig = LauncherDownLoadConfig.Parse(val);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("config.Id", regionId);
			buffer[1] = ("config", launcherDownLoadConfig);
			buffer[2] = ("rs.IsValid();", ((UnrealObject)val).IsValid());
			instance.Info("GetDownLoadTabConfig", buffer);
			return launcherDownLoadConfig;
		}
		finally
		{
			val.Release();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherConfigLib? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherConfigLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
