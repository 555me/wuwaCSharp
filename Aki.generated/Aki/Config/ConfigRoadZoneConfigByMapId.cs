using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoadZoneConfigByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roadzoneconfig.db";

	private const string FILE = "UniverseEditor/LevelPlay/RoadZoneConfig.csv";

	private const string TABLE = "RoadZoneConfig";

	private const string COMMAND = "select BinData from `RoadZoneConfig` where MapId=?";

	private const string KEY_PREFIX = "RoadZoneConfigByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoadZoneConfigByMapId()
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
			("语句", "select BinData from `RoadZoneConfig` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roadzoneconfig.db", "select BinData from `RoadZoneConfig` where MapId=?");
	}

	public static RoadZoneConfig? GetConfig(int p0MapId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoadZoneConfigByMapId"}#{p0MapId}");
			if (configBuffer != null)
			{
				return RoadZoneConfig.GetRootAsRoadZoneConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		RoadZoneConfig rootAsRoadZoneConfig = RoadZoneConfig.GetRootAsRoadZoneConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoadZoneConfigByMapId"}#{p0MapId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoadZoneConfig;
	}
}
