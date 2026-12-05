using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapFogByAreaId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mapfog.db";

	private const string FILE = "d.地图迷雾.xlsx";

	private const string TABLE = "MapFog";

	private const string COMMAND = "select BinData from `MapFog` where AreaId=?";

	private const string KEY_PREFIX = "MapFogByAreaId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapFogByAreaId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mapfog.db"),
			("文件", "d.地图迷雾.xlsx"),
			("表名", "MapFog"),
			("语句", "select BinData from `MapFog` where AreaId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mapfog.db", "select BinData from `MapFog` where AreaId=?");
	}

	public static IReadOnlyList<MapFog>? GetConfigList(int p0AreaId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapFog> readOnlyList = (IReadOnlyList<MapFog>)ConfigCommon.GetConfig($"{"MapFogByAreaId"}#{p0AreaId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AreaId", (object)p0AreaId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AreaId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MapFog> list = new List<MapFog>();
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
			MapFog rootAsMapFog = MapFog.GetRootAsMapFog(new ByteBuffer(array));
			list.Add(rootAsMapFog);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MapFogByAreaId"}#{p0AreaId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
