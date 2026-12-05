using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTreeChapterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questtree.db";

	private const string FILE = "r.任务树.xlsx";

	private const string TABLE = "QuestTreeChapter";

	private const string COMMAND = "select BinData from `QuestTreeChapter`";

	private const string KEY_PREFIX = "QuestTreeChapterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTreeChapterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questtree.db"),
			("文件", "r.任务树.xlsx"),
			("表名", "QuestTreeChapter"),
			("语句", "select BinData from `QuestTreeChapter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questtree.db", "select BinData from `QuestTreeChapter`");
	}

	public static IReadOnlyList<QuestTreeChapter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestTreeChapter> readOnlyList = (IReadOnlyList<QuestTreeChapter>)ConfigCommon.GetConfig("QuestTreeChapterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestTreeChapter> list = new List<QuestTreeChapter>();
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
			QuestTreeChapter rootAsQuestTreeChapter = QuestTreeChapter.GetRootAsQuestTreeChapter(new ByteBuffer(array));
			list.Add(rootAsQuestTreeChapter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestTreeChapterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
