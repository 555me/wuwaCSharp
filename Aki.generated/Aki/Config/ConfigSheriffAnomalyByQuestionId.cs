using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSheriffAnomalyByQuestionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sheriff.db";

	private const string FILE = "m.明慎台系统.xlsx";

	private const string TABLE = "SheriffAnomaly";

	private const string COMMAND = "select BinData from `SheriffAnomaly` where QuestionId=?";

	private const string KEY_PREFIX = "SheriffAnomalyByQuestionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSheriffAnomalyByQuestionId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_sheriff.db"),
			("文件", "m.明慎台系统.xlsx"),
			("表名", "SheriffAnomaly"),
			("语句", "select BinData from `SheriffAnomaly` where QuestionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sheriff.db", "select BinData from `SheriffAnomaly` where QuestionId=?");
	}

	public static SheriffAnomaly? GetConfig(int p0QuestionId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SheriffAnomalyByQuestionId"}#{p0QuestionId}");
			if (configBuffer != null)
			{
				return SheriffAnomaly.GetRootAsSheriffAnomaly(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QuestionId", (object)p0QuestionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QuestionId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SheriffAnomaly rootAsSheriffAnomaly = SheriffAnomaly.GetRootAsSheriffAnomaly(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SheriffAnomalyByQuestionId"}#{p0QuestionId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSheriffAnomaly;
	}
}
