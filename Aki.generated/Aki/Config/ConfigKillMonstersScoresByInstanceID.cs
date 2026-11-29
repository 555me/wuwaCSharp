using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKillMonstersScoresByInstanceID : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_takeweeds.db";

	private const string FILE = "g.割草活动.xlsx";

	private const string TABLE = "KillMonstersScores";

	private const string COMMAND = "select BinData from `KillMonstersScores` where InstanceID=?";

	private const string KEY_PREFIX = "KillMonstersScoresByInstanceID";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKillMonstersScoresByInstanceID()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_takeweeds.db"),
			("文件", "g.割草活动.xlsx"),
			("表名", "KillMonstersScores"),
			("语句", "select BinData from `KillMonstersScores` where InstanceID=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_takeweeds.db", "select BinData from `KillMonstersScores` where InstanceID=?");
	}

	public static KillMonstersScores? GetConfig(int p0InstanceID, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"KillMonstersScoresByInstanceID"}#{p0InstanceID}");
			if (configBuffer != null)
			{
				return KillMonstersScores.GetRootAsKillMonstersScores(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstanceID", (object)p0InstanceID));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstanceID, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		KillMonstersScores rootAsKillMonstersScores = KillMonstersScores.GetRootAsKillMonstersScores(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"KillMonstersScoresByInstanceID"}#{p0InstanceID}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsKillMonstersScores;
	}
}
