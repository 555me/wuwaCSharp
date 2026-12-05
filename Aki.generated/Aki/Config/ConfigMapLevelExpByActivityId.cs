using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapLevelExpByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitymaptravel.db";

	private const string FILE = "d.地图主题活动.xlsx";

	private const string TABLE = "MapLevelExp";

	private const string COMMAND = "select BinData from `MapLevelExp` where ActivityId=?";

	private const string KEY_PREFIX = "MapLevelExpByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapLevelExpByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activitymaptravel.db"),
			("文件", "d.地图主题活动.xlsx"),
			("表名", "MapLevelExp"),
			("语句", "select BinData from `MapLevelExp` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitymaptravel.db", "select BinData from `MapLevelExp` where ActivityId=?");
	}

	public static IReadOnlyList<MapLevelExp>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapLevelExp> readOnlyList = (IReadOnlyList<MapLevelExp>)ConfigCommon.GetConfig($"{"MapLevelExpByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MapLevelExp> list = new List<MapLevelExp>();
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
			MapLevelExp rootAsMapLevelExp = MapLevelExp.GetRootAsMapLevelExp(new ByteBuffer(array));
			list.Add(rootAsMapLevelExp);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MapLevelExpByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
