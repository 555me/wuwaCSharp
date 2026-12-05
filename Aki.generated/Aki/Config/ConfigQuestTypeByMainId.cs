using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTypeByMainId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questtype.db";

	private const string FILE = "r.任务类型.xlsx";

	private const string TABLE = "QuestType";

	private const string COMMAND = "select BinData from `QuestType` where MainId=?";

	private const string KEY_PREFIX = "QuestTypeByMainId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTypeByMainId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questtype.db"),
			("文件", "r.任务类型.xlsx"),
			("表名", "QuestType"),
			("语句", "select BinData from `QuestType` where MainId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questtype.db", "select BinData from `QuestType` where MainId=?");
	}

	public static IReadOnlyList<QuestType>? GetConfigList(int p0MainId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestType> readOnlyList = (IReadOnlyList<QuestType>)ConfigCommon.GetConfig($"{"QuestTypeByMainId"}#{p0MainId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MainId", (object)p0MainId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MainId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<QuestType> list = new List<QuestType>();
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
			QuestType rootAsQuestType = QuestType.GetRootAsQuestType(new ByteBuffer(array));
			list.Add(rootAsQuestType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"QuestTypeByMainId"}#{p0MainId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
