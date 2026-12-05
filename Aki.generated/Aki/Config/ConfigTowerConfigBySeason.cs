using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerConfigBySeason : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tower.db";

	private const string FILE = "p.爬塔新.xlsx";

	private const string TABLE = "TowerConfig";

	private const string COMMAND = "select BinData from `TowerConfig` where Season = ?";

	private const string KEY_PREFIX = "TowerConfigBySeason";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerConfigBySeason()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tower.db"),
			("文件", "p.爬塔新.xlsx"),
			("表名", "TowerConfig"),
			("语句", "select BinData from `TowerConfig` where Season = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tower.db", "select BinData from `TowerConfig` where Season = ?");
	}

	public static IReadOnlyList<TowerConfig>? GetConfigList(int p0Season, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerConfig> readOnlyList = (IReadOnlyList<TowerConfig>)ConfigCommon.GetConfig($"{"TowerConfigBySeason"}#{p0Season}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Season", (object)p0Season));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Season, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TowerConfig> list = new List<TowerConfig>();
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
			TowerConfig rootAsTowerConfig = TowerConfig.GetRootAsTowerConfig(new ByteBuffer(array));
			list.Add(rootAsTowerConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TowerConfigBySeason"}#{p0Season}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
