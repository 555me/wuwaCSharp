using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefenceMapMarkAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefenceMapMark";

	private const string COMMAND = "select BinData from `TowerDefenceMapMark`";

	private const string KEY_PREFIX = "TowerDefenceMapMarkAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefenceMapMarkAll()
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
			("表名", "TowerDefenceMapMark"),
			("语句", "select BinData from `TowerDefenceMapMark`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefenceMapMark`");
	}

	public static IReadOnlyList<TowerDefenceMapMark>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerDefenceMapMark> readOnlyList = (IReadOnlyList<TowerDefenceMapMark>)ConfigCommon.GetConfig("TowerDefenceMapMarkAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TowerDefenceMapMark> list = new List<TowerDefenceMapMark>();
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
			TowerDefenceMapMark rootAsTowerDefenceMapMark = TowerDefenceMapMark.GetRootAsTowerDefenceMapMark(new ByteBuffer(array));
			list.Add(rootAsTowerDefenceMapMark);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TowerDefenceMapMarkAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
