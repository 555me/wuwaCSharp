using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityQuestConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityquestconfig.db";

	private const string FILE = "h.活动任务.xlsx";

	private const string TABLE = "ActivityQuestConfig";

	private const string COMMAND = "select BinData from `ActivityQuestConfig`";

	private const string KEY_PREFIX = "ActivityQuestConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityQuestConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activityquestconfig.db"),
			("文件", "h.活动任务.xlsx"),
			("表名", "ActivityQuestConfig"),
			("语句", "select BinData from `ActivityQuestConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityquestconfig.db", "select BinData from `ActivityQuestConfig`");
	}

	public static IReadOnlyList<ActivityQuestConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivityQuestConfig> readOnlyList = (IReadOnlyList<ActivityQuestConfig>)ConfigCommon.GetConfig("ActivityQuestConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ActivityQuestConfig> list = new List<ActivityQuestConfig>();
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
			ActivityQuestConfig rootAsActivityQuestConfig = ActivityQuestConfig.GetRootAsActivityQuestConfig(new ByteBuffer(array));
			list.Add(rootAsActivityQuestConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ActivityQuestConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
