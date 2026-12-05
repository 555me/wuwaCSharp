using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestReachableBlockByQuestId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questreachableblock.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/QuestReachableBlock.csv";

	private const string TABLE = "QuestReachableBlock";

	private const string COMMAND = "select BinData from `QuestReachableBlock` where QuestId=?";

	private const string KEY_PREFIX = "QuestReachableBlockByQuestId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestReachableBlockByQuestId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questreachableblock.db"),
			("文件", "UniverseEditor/QuestRefMapBlockConfig/QuestReachableBlock.csv"),
			("表名", "QuestReachableBlock"),
			("语句", "select BinData from `QuestReachableBlock` where QuestId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questreachableblock.db", "select BinData from `QuestReachableBlock` where QuestId=?");
	}

	public static QuestReachableBlock? GetConfig(int p0QuestId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuestReachableBlockByQuestId"}#{p0QuestId}");
			if (configBuffer != null)
			{
				return QuestReachableBlock.GetRootAsQuestReachableBlock(configBuffer);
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
		QuestReachableBlock rootAsQuestReachableBlock = QuestReachableBlock.GetRootAsQuestReachableBlock(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuestReachableBlockByQuestId"}#{p0QuestId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestReachableBlock;
	}
}
