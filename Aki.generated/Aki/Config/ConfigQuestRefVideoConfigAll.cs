using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestRefVideoConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questrefvideo.db";

	private const string FILE = "UniverseEditor/QuestRefVideoConfig/任务视频资源映射_Json_QuestRefMp4Config.csv";

	private const string TABLE = "QuestRefVideoConfig";

	private const string COMMAND = "select BinData from `QuestRefVideoConfig`";

	private const string KEY_PREFIX = "QuestRefVideoConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestRefVideoConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questrefvideo.db"),
			("文件", "UniverseEditor/QuestRefVideoConfig/任务视频资源映射_Json_QuestRefMp4Config.csv"),
			("表名", "QuestRefVideoConfig"),
			("语句", "select BinData from `QuestRefVideoConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questrefvideo.db", "select BinData from `QuestRefVideoConfig`");
	}

	public static IReadOnlyList<QuestRefVideoConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestRefVideoConfig> readOnlyList = (IReadOnlyList<QuestRefVideoConfig>)ConfigCommon.GetConfig("QuestRefVideoConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestRefVideoConfig> list = new List<QuestRefVideoConfig>();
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
			QuestRefVideoConfig rootAsQuestRefVideoConfig = QuestRefVideoConfig.GetRootAsQuestRefVideoConfig(new ByteBuffer(array));
			list.Add(rootAsQuestRefVideoConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestRefVideoConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
