using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestRefMapBlockConfigByQuestId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questrefmapblock.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/QuestRefMapBlock.csv";

	private const string TABLE = "QuestRefMapBlockConfig";

	private const string COMMAND = "select BinData from `QuestRefMapBlockConfig` where QuestId=?";

	private const string KEY_PREFIX = "QuestRefMapBlockConfigByQuestId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestRefMapBlockConfigByQuestId()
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
			("语句", "select BinData from `QuestRefMapBlockConfig` where QuestId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questrefmapblock.db", "select BinData from `QuestRefMapBlockConfig` where QuestId=?");
	}

	public static QuestRefMapBlockConfig? GetConfig(int p0QuestId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuestRefMapBlockConfigByQuestId"}#{p0QuestId}");
			if (configBuffer != null)
			{
				return QuestRefMapBlockConfig.GetRootAsQuestRefMapBlockConfig(configBuffer);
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
		QuestRefMapBlockConfig rootAsQuestRefMapBlockConfig = QuestRefMapBlockConfig.GetRootAsQuestRefMapBlockConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuestRefMapBlockConfigByQuestId"}#{p0QuestId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestRefMapBlockConfig;
	}
}
