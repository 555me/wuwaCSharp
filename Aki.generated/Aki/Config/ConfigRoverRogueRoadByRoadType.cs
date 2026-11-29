using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueRoadByRoadType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_关卡.xlsx";

	private const string TABLE = "RoverRogueRoad";

	private const string COMMAND = "select BinData from `RoverRogueRoad` where RoadType=?";

	private const string KEY_PREFIX = "RoverRogueRoadByRoadType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueRoadByRoadType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roverlike.db"),
			("文件", "f.俯视肉鸽_关卡.xlsx"),
			("表名", "RoverRogueRoad"),
			("语句", "select BinData from `RoverRogueRoad` where RoadType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueRoad` where RoadType=?");
	}

	public static IReadOnlyList<RoverRogueRoad>? GetConfigList(int p0RoadType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoverRogueRoad> readOnlyList = (IReadOnlyList<RoverRogueRoad>)ConfigCommon.GetConfig($"{"RoverRogueRoadByRoadType"}#{p0RoadType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoadType", (object)p0RoadType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoadType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RoverRogueRoad> list = new List<RoverRogueRoad>();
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
			RoverRogueRoad rootAsRoverRogueRoad = RoverRogueRoad.GetRootAsRoverRogueRoad(new ByteBuffer(array));
			list.Add(rootAsRoverRogueRoad);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoverRogueRoadByRoadType"}#{p0RoadType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
