using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTrackingConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questtrackingconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/r.任务追踪配置/*.csv*";

	private const string TABLE = "QuestTrackingConfig";

	private const string COMMAND = "select BinData from `QuestTrackingConfig`";

	private const string KEY_PREFIX = "QuestTrackingConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTrackingConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questtrackingconfig.db"),
			("文件", "k.可视化编辑/c.Csv/r.任务追踪配置/*.csv*"),
			("表名", "QuestTrackingConfig"),
			("语句", "select BinData from `QuestTrackingConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questtrackingconfig.db", "select BinData from `QuestTrackingConfig`");
	}

	public static IReadOnlyList<QuestTrackingConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestTrackingConfig> readOnlyList = (IReadOnlyList<QuestTrackingConfig>)ConfigCommon.GetConfig("QuestTrackingConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestTrackingConfig> list = new List<QuestTrackingConfig>();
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
			QuestTrackingConfig rootAsQuestTrackingConfig = QuestTrackingConfig.GetRootAsQuestTrackingConfig(new ByteBuffer(array));
			list.Add(rootAsQuestTrackingConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestTrackingConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
