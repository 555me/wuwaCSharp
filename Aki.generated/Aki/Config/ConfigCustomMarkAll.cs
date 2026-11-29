using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCustomMarkAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map_mark.db";

	private const string FILE = "d.地图标记.xlsx";

	private const string TABLE = "CustomMark";

	private const string COMMAND = "select BinData from `CustomMark`";

	private const string KEY_PREFIX = "CustomMarkAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCustomMarkAll()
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
			("表名", "CustomMark"),
			("语句", "select BinData from `CustomMark`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map_mark.db", "select BinData from `CustomMark`");
	}

	public static IReadOnlyList<CustomMark>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CustomMark> readOnlyList = (IReadOnlyList<CustomMark>)ConfigCommon.GetConfig("CustomMarkAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CustomMark> list = new List<CustomMark>();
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
			CustomMark rootAsCustomMark = CustomMark.GetRootAsCustomMark(new ByteBuffer(array));
			list.Add(rootAsCustomMark);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CustomMarkAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
