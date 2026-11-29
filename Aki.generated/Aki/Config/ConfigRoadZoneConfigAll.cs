using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoadZoneConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roadzoneconfig.db";

	private const string FILE = "UniverseEditor/LevelPlay/RoadZoneConfig.csv";

	private const string TABLE = "RoadZoneConfig";

	private const string COMMAND = "select BinData from `RoadZoneConfig`";

	private const string KEY_PREFIX = "RoadZoneConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoadZoneConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roadzoneconfig.db"),
			("文件", "UniverseEditor/LevelPlay/RoadZoneConfig.csv"),
			("表名", "RoadZoneConfig"),
			("语句", "select BinData from `RoadZoneConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roadzoneconfig.db", "select BinData from `RoadZoneConfig`");
	}

	public static IReadOnlyList<RoadZoneConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoadZoneConfig> readOnlyList = (IReadOnlyList<RoadZoneConfig>)ConfigCommon.GetConfig("RoadZoneConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoadZoneConfig> list = new List<RoadZoneConfig>();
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
			RoadZoneConfig rootAsRoadZoneConfig = RoadZoneConfig.GetRootAsRoadZoneConfig(new ByteBuffer(array));
			list.Add(rootAsRoadZoneConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoadZoneConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
