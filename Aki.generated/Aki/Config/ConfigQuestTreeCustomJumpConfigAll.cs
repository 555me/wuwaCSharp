using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestTreeCustomJumpConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questtreecustomjumpconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/r.任务树定制跳转/*.csv*";

	private const string TABLE = "QuestTreeCustomJumpConfig";

	private const string COMMAND = "select BinData from `QuestTreeCustomJumpConfig`";

	private const string KEY_PREFIX = "QuestTreeCustomJumpConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestTreeCustomJumpConfigAll()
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
			("语句", "select BinData from `QuestTreeCustomJumpConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questtreecustomjumpconfig.db", "select BinData from `QuestTreeCustomJumpConfig`");
	}

	public static IReadOnlyList<QuestTreeCustomJumpConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestTreeCustomJumpConfig> readOnlyList = (IReadOnlyList<QuestTreeCustomJumpConfig>)ConfigCommon.GetConfig("QuestTreeCustomJumpConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestTreeCustomJumpConfig> list = new List<QuestTreeCustomJumpConfig>();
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
			QuestTreeCustomJumpConfig rootAsQuestTreeCustomJumpConfig = QuestTreeCustomJumpConfig.GetRootAsQuestTreeCustomJumpConfig(new ByteBuffer(array));
			list.Add(rootAsQuestTreeCustomJumpConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestTreeCustomJumpConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
