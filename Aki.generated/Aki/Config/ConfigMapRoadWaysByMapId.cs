using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapRoadWaysByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map.db";

	private const string FILE = "d.地图.xlsx";

	private const string TABLE = "MapRoadWays";

	private const string COMMAND = "select BinData from `MapRoadWays` where MapId=?";

	private const string KEY_PREFIX = "MapRoadWaysByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapRoadWaysByMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_map.db"),
			("文件", "d.地图.xlsx"),
			("表名", "MapRoadWays"),
			("语句", "select BinData from `MapRoadWays` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map.db", "select BinData from `MapRoadWays` where MapId=?");
	}

	public static IReadOnlyList<MapRoadWays>? GetConfigList(int p0MapId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapRoadWays> readOnlyList = (IReadOnlyList<MapRoadWays>)ConfigCommon.GetConfig($"{"MapRoadWaysByMapId"}#{p0MapId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MapRoadWays> list = new List<MapRoadWays>();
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
			MapRoadWays rootAsMapRoadWays = MapRoadWays.GetRootAsMapRoadWays(new ByteBuffer(array));
			list.Add(rootAsMapRoadWays);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MapRoadWaysByMapId"}#{p0MapId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
