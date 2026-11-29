using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestRefMapBlockConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questrefmapblock.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/QuestRefMapBlock.csv";

	private const string TABLE = "QuestRefMapBlockConfig";

	private const string COMMAND = "select BinData from `QuestRefMapBlockConfig`";

	private const string KEY_PREFIX = "QuestRefMapBlockConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestRefMapBlockConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questrefmapblock.db"),
			("文件", "UniverseEditor/QuestRefMapBlockConfig/QuestRefMapBlock.csv"),
			("表名", "QuestRefMapBlockConfig"),
			("语句", "select BinData from `QuestRefMapBlockConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questrefmapblock.db", "select BinData from `QuestRefMapBlockConfig`");
	}

	public static IReadOnlyList<QuestRefMapBlockConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestRefMapBlockConfig> readOnlyList = (IReadOnlyList<QuestRefMapBlockConfig>)ConfigCommon.GetConfig("QuestRefMapBlockConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestRefMapBlockConfig> list = new List<QuestRefMapBlockConfig>();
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
			QuestRefMapBlockConfig rootAsQuestRefMapBlockConfig = QuestRefMapBlockConfig.GetRootAsQuestRefMapBlockConfig(new ByteBuffer(array));
			list.Add(rootAsQuestRefMapBlockConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestRefMapBlockConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
