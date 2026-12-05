using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapPeriodicActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map.db";

	private const string FILE = "d.地图.xlsx";

	private const string TABLE = "MapPeriodicActivity";

	private const string COMMAND = "select BinData from `MapPeriodicActivity`";

	private const string KEY_PREFIX = "MapPeriodicActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapPeriodicActivityAll()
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
			("表名", "MapPeriodicActivity"),
			("语句", "select BinData from `MapPeriodicActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map.db", "select BinData from `MapPeriodicActivity`");
	}

	public static IReadOnlyList<MapPeriodicActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapPeriodicActivity> readOnlyList = (IReadOnlyList<MapPeriodicActivity>)ConfigCommon.GetConfig("MapPeriodicActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MapPeriodicActivity> list = new List<MapPeriodicActivity>();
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
			MapPeriodicActivity rootAsMapPeriodicActivity = MapPeriodicActivity.GetRootAsMapPeriodicActivity(new ByteBuffer(array));
			list.Add(rootAsMapPeriodicActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MapPeriodicActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
