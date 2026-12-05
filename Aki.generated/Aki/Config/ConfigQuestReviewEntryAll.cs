using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestReviewEntryAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questreview.db";

	private const string FILE = "j.剧情历程.xlsx";

	private const string TABLE = "QuestReviewEntry";

	private const string COMMAND = "select BinData from `QuestReviewEntry`";

	private const string KEY_PREFIX = "QuestReviewEntryAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestReviewEntryAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questreview.db"),
			("文件", "j.剧情历程.xlsx"),
			("表名", "QuestReviewEntry"),
			("语句", "select BinData from `QuestReviewEntry`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questreview.db", "select BinData from `QuestReviewEntry`");
	}

	public static IReadOnlyList<QuestReviewEntry>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestReviewEntry> readOnlyList = (IReadOnlyList<QuestReviewEntry>)ConfigCommon.GetConfig("QuestReviewEntryAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestReviewEntry> list = new List<QuestReviewEntry>();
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
			QuestReviewEntry rootAsQuestReviewEntry = QuestReviewEntry.GetRootAsQuestReviewEntry(new ByteBuffer(array));
			list.Add(rootAsQuestReviewEntry);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestReviewEntryAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
