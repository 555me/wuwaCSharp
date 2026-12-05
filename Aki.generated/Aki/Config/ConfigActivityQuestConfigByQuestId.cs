using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityQuestConfigByQuestId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityquestconfig.db";

	private const string FILE = "h.活动任务.xlsx";

	private const string TABLE = "ActivityQuestConfig";

	private const string COMMAND = "select BinData from `ActivityQuestConfig` where QuestId=?";

	private const string KEY_PREFIX = "ActivityQuestConfigByQuestId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityQuestConfigByQuestId()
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
			("语句", "select BinData from `ActivityQuestConfig` where QuestId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityquestconfig.db", "select BinData from `ActivityQuestConfig` where QuestId=?");
	}

	public static ActivityQuestConfig? GetConfig(int p0QuestId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ActivityQuestConfigByQuestId"}#{p0QuestId}");
			if (configBuffer != null)
			{
				return ActivityQuestConfig.GetRootAsActivityQuestConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QuestId", (object)p0QuestId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QuestId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		ActivityQuestConfig rootAsActivityQuestConfig = ActivityQuestConfig.GetRootAsActivityQuestConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ActivityQuestConfigByQuestId"}#{p0QuestId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsActivityQuestConfig;
	}
}
