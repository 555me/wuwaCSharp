using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterPerformanceConfById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_monster_info.db";

	private const string FILE = "g.怪物战斗配置.xlsx";

	private const string TABLE = "MonsterPerformanceConf";

	private const string COMMAND = "select BinData from `MonsterPerformanceConf` where MonsterPerformanceId=?";

	private const string KEY_PREFIX = "MonsterPerformanceConfById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterPerformanceConfById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_monster_info.db"),
			("文件", "g.怪物战斗配置.xlsx"),
			("表名", "MonsterPerformanceConf"),
			("语句", "select BinData from `MonsterPerformanceConf` where MonsterPerformanceId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_monster_info.db", "select BinData from `MonsterPerformanceConf` where MonsterPerformanceId=?");
	}

	public static IReadOnlyList<MonsterPerformanceConf>? GetConfigList(int p0MonsterPerformanceId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MonsterPerformanceConf> readOnlyList = (IReadOnlyList<MonsterPerformanceConf>)ConfigCommon.GetConfig($"{"MonsterPerformanceConfById"}#{p0MonsterPerformanceId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MonsterPerformanceId", (object)p0MonsterPerformanceId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MonsterPerformanceId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MonsterPerformanceConf> list = new List<MonsterPerformanceConf>();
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
			MonsterPerformanceConf rootAsMonsterPerformanceConf = MonsterPerformanceConf.GetRootAsMonsterPerformanceConf(new ByteBuffer(array));
			list.Add(rootAsMonsterPerformanceConf);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MonsterPerformanceConfById"}#{p0MonsterPerformanceId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
