using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefencePhantomLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefencePhantomLevel";

	private const string COMMAND = "select BinData from `TowerDefencePhantomLevel`";

	private const string KEY_PREFIX = "TowerDefencePhantomLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefencePhantomLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_towerdefense.db"),
			("文件", "l.联机塔防活动.xlsx"),
			("表名", "TowerDefencePhantomLevel"),
			("语句", "select BinData from `TowerDefencePhantomLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefencePhantomLevel`");
	}

	public static IReadOnlyList<TowerDefencePhantomLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerDefencePhantomLevel> readOnlyList = (IReadOnlyList<TowerDefencePhantomLevel>)ConfigCommon.GetConfig("TowerDefencePhantomLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TowerDefencePhantomLevel> list = new List<TowerDefencePhantomLevel>();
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
			TowerDefencePhantomLevel rootAsTowerDefencePhantomLevel = TowerDefencePhantomLevel.GetRootAsTowerDefencePhantomLevel(new ByteBuffer(array));
			list.Add(rootAsTowerDefencePhantomLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TowerDefencePhantomLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
