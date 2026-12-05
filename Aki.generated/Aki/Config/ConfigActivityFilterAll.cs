using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityFilterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activity.db";

	private const string FILE = "h.活动.xlsx";

	private const string TABLE = "ActivityFilter";

	private const string COMMAND = "select BinData from `ActivityFilter`";

	private const string KEY_PREFIX = "ActivityFilterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityFilterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activity.db"),
			("文件", "h.活动.xlsx"),
			("表名", "ActivityFilter"),
			("语句", "select BinData from `ActivityFilter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activity.db", "select BinData from `ActivityFilter`");
	}

	public static IReadOnlyList<ActivityFilter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivityFilter> readOnlyList = (IReadOnlyList<ActivityFilter>)ConfigCommon.GetConfig("ActivityFilterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ActivityFilter> list = new List<ActivityFilter>();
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
			ActivityFilter rootAsActivityFilter = ActivityFilter.GetRootAsActivityFilter(new ByteBuffer(array));
			list.Add(rootAsActivityFilter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ActivityFilterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
