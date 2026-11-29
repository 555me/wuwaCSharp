using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTreeCustomJumpConfigByQuestIdAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questtreecustomjumpconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/r.任务树定制跳转/*.csv*";

	private const string TABLE = "QuestTreeCustomJumpConfig";

	private const string COMMAND = "select BinData from `QuestTreeCustomJumpConfig` where QuestId=? AND PreConditionType=?";

	private const string KEY_PREFIX = "QuestTreeCustomJumpConfigByQuestIdAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTreeCustomJumpConfigByQuestIdAndType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questtreecustomjumpconfig.db"),
			("文件", "k.可视化编辑/c.Csv/r.任务树定制跳转/*.csv*"),
			("表名", "QuestTreeCustomJumpConfig"),
			("语句", "select BinData from `QuestTreeCustomJumpConfig` where QuestId=? AND PreConditionType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questtreecustomjumpconfig.db", "select BinData from `QuestTreeCustomJumpConfig` where QuestId=? AND PreConditionType=?");
	}

	public static QuestTreeCustomJumpConfig? GetConfig(int p0QuestId, string p1PreConditionType, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuestTreeCustomJumpConfigByQuestIdAndType"}#{p0QuestId}#{p1PreConditionType}");
			if (configBuffer != null)
			{
				return QuestTreeCustomJumpConfig.GetRootAsQuestTreeCustomJumpConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QuestId", (object)p0QuestId));
		((List<(string, object)>)(object)LogPair).Add(("PreConditionType", (object)p1PreConditionType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QuestId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1PreConditionType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		QuestTreeCustomJumpConfig rootAsQuestTreeCustomJumpConfig = QuestTreeCustomJumpConfig.GetRootAsQuestTreeCustomJumpConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuestTreeCustomJumpConfigByQuestIdAndType"}#{p0QuestId}#{p1PreConditionType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestTreeCustomJumpConfig;
	}
}
