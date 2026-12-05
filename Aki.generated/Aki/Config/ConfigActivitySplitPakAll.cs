using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivitySplitPakAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activity.db";

	private const string FILE = "h.活动.xlsx";

	private const string TABLE = "ActivitySplitPak";

	private const string COMMAND = "select BinData from `ActivitySplitPak`";

	private const string KEY_PREFIX = "ActivitySplitPakAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivitySplitPakAll()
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
			("表名", "ActivitySplitPak"),
			("语句", "select BinData from `ActivitySplitPak`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activity.db", "select BinData from `ActivitySplitPak`");
	}

	public static IReadOnlyList<ActivitySplitPak>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivitySplitPak> readOnlyList = (IReadOnlyList<ActivitySplitPak>)ConfigCommon.GetConfig("ActivitySplitPakAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ActivitySplitPak> list = new List<ActivitySplitPak>();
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
			ActivitySplitPak rootAsActivitySplitPak = ActivitySplitPak.GetRootAsActivitySplitPak(new ByteBuffer(array));
			list.Add(rootAsActivitySplitPak);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ActivitySplitPakAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
