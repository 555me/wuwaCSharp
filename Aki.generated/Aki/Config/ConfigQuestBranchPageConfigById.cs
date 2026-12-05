using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestBranchPageConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questmultiline.db";

	private const string FILE = "r.任务分线.xlsx";

	private const string TABLE = "QuestBranchPageConfig";

	private const string COMMAND = "select BinData from `QuestBranchPageConfig` where Id=?";

	private const string KEY_PREFIX = "QuestBranchPageConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestBranchPageConfigById()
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
			("表名", "QuestBranchPageConfig"),
			("语句", "select BinData from `QuestBranchPageConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questmultiline.db", "select BinData from `QuestBranchPageConfig` where Id=?");
	}

	public static QuestBranchPageConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuestBranchPageConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return QuestBranchPageConfig.GetRootAsQuestBranchPageConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		QuestBranchPageConfig rootAsQuestBranchPageConfig = QuestBranchPageConfig.GetRootAsQuestBranchPageConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuestBranchPageConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestBranchPageConfig;
	}
}
