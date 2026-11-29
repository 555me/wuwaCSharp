using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTimePointConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questmultiline.db";

	private const string FILE = "r.任务分线.xlsx";

	private const string TABLE = "QuestTimePointConfig";

	private const string COMMAND = "select BinData from `QuestTimePointConfig`";

	private const string KEY_PREFIX = "QuestTimePointConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTimePointConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questmultiline.db"),
			("文件", "r.任务分线.xlsx"),
			("表名", "QuestTimePointConfig"),
			("语句", "select BinData from `QuestTimePointConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questmultiline.db", "select BinData from `QuestTimePointConfig`");
	}

	public static IReadOnlyList<QuestTimePointConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestTimePointConfig> readOnlyList = (IReadOnlyList<QuestTimePointConfig>)ConfigCommon.GetConfig("QuestTimePointConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestTimePointConfig> list = new List<QuestTimePointConfig>();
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
			QuestTimePointConfig rootAsQuestTimePointConfig = QuestTimePointConfig.GetRootAsQuestTimePointConfig(new ByteBuffer(array));
			list.Add(rootAsQuestTimePointConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestTimePointConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
