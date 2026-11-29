using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGeographLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_geograph.db";

	private const string FILE = "d.地理活动.xlsx";

	private const string TABLE = "GeographLevel";

	private const string COMMAND = "select BinData from `GeographLevel`";

	private const string KEY_PREFIX = "GeographLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGeographLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_geograph.db"),
			("文件", "d.地理活动.xlsx"),
			("表名", "GeographLevel"),
			("语句", "select BinData from `GeographLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_geograph.db", "select BinData from `GeographLevel`");
	}

	public static IReadOnlyList<GeographLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GeographLevel> readOnlyList = (IReadOnlyList<GeographLevel>)ConfigCommon.GetConfig("GeographLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GeographLevel> list = new List<GeographLevel>();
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
			GeographLevel rootAsGeographLevel = GeographLevel.GetRootAsGeographLevel(new ByteBuffer(array));
			list.Add(rootAsGeographLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GeographLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
