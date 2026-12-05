using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewTowerLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newtower.db";

	private const string FILE = "x.3.0新爬塔.xlsx";

	private const string TABLE = "NewTowerLevel";

	private const string COMMAND = "select BinData from `NewTowerLevel`";

	private const string KEY_PREFIX = "NewTowerLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewTowerLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newtower.db"),
			("文件", "x.3.0新爬塔.xlsx"),
			("表名", "NewTowerLevel"),
			("语句", "select BinData from `NewTowerLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newtower.db", "select BinData from `NewTowerLevel`");
	}

	public static IReadOnlyList<NewTowerLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewTowerLevel> readOnlyList = (IReadOnlyList<NewTowerLevel>)ConfigCommon.GetConfig("NewTowerLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewTowerLevel> list = new List<NewTowerLevel>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			NewTowerLevel rootAsNewTowerLevel = NewTowerLevel.GetRootAsNewTowerLevel(new ByteBuffer(array));
			list.Add(rootAsNewTowerLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewTowerLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
