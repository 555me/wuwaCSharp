using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestNodeDataByKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questnodedata.db";

	private const string FILE = "UniverseEditor/Quest/节点_*";

	private const string TABLE = "QuestNodeData";

	private const string COMMAND = "select BinData from `QuestNodeData` where Key=?";

	private const string KEY_PREFIX = "QuestNodeDataByKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestNodeDataByKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questnodedata.db"),
			("文件", "UniverseEditor/Quest/节点_*"),
			("表名", "QuestNodeData"),
			("语句", "select BinData from `QuestNodeData` where Key=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questnodedata.db", "select BinData from `QuestNodeData` where Key=?");
	}

	public static QuestNodeData? GetConfig(string p0Key, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("QuestNodeDataByKey#" + p0Key);
			if (configBuffer != null)
			{
				return QuestNodeData.GetRootAsQuestNodeData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Key", (object)p0Key));
		if (!ConfigCommon.BindString(HandleId, 1, p0Key, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		QuestNodeData rootAsQuestNodeData = QuestNodeData.GetRootAsQuestNodeData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("QuestNodeDataByKey#" + p0Key, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestNodeData;
	}
}
