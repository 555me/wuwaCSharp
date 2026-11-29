using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapMarkHasEntityConfigId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map_mark.db";

	private const string FILE = "d.地图标记.xlsx";

	private const string TABLE = "MapMark";

	private const string COMMAND = "select BinData from `MapMark` where EntityConfigId > 0";

	private const string KEY_PREFIX = "MapMarkHasEntityConfigId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapMarkHasEntityConfigId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_map_mark.db"),
			("文件", "d.地图标记.xlsx"),
			("表名", "MapMark"),
			("语句", "select BinData from `MapMark` where EntityConfigId > 0")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map_mark.db", "select BinData from `MapMark` where EntityConfigId > 0");
	}

	public static IReadOnlyList<MapMark>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapMark> readOnlyList = (IReadOnlyList<MapMark>)ConfigCommon.GetConfig("MapMarkHasEntityConfigId");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MapMark> list = new List<MapMark>();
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
			MapMark rootAsMapMark = MapMark.GetRootAsMapMark(new ByteBuffer(array));
			list.Add(rootAsMapMark);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MapMarkHasEntityConfigId", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
