using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDynamicMapMarkAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map_mark.db";

	private const string FILE = "d.地图标记.xlsx";

	private const string TABLE = "DynamicMapMark";

	private const string COMMAND = "select BinData from `DynamicMapMark`";

	private const string KEY_PREFIX = "DynamicMapMarkAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDynamicMapMarkAll()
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
			("表名", "DynamicMapMark"),
			("语句", "select BinData from `DynamicMapMark`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map_mark.db", "select BinData from `DynamicMapMark`");
	}

	public static IReadOnlyList<DynamicMapMark>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DynamicMapMark> readOnlyList = (IReadOnlyList<DynamicMapMark>)ConfigCommon.GetConfig("DynamicMapMarkAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DynamicMapMark> list = new List<DynamicMapMark>();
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
			DynamicMapMark rootAsDynamicMapMark = DynamicMapMark.GetRootAsDynamicMapMark(new ByteBuffer(array));
			list.Add(rootAsDynamicMapMark);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DynamicMapMarkAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
