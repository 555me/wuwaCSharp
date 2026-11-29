using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressBonusRewardByIdAndGrade : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressBonusReward";

	private const string COMMAND = "select BinData from `RegressBonusReward` where Id=? And Grade=?";

	private const string KEY_PREFIX = "RegressBonusRewardByIdAndGrade";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressBonusRewardByIdAndGrade()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_regressactivity.db"),
			("文件", "h.回流活动(新).xlsx"),
			("表名", "RegressBonusReward"),
			("语句", "select BinData from `RegressBonusReward` where Id=? And Grade=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressBonusReward` where Id=? And Grade=?");
	}

	public static RegressBonusReward? GetConfig(int p0Id, int p1Grade, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RegressBonusRewardByIdAndGrade"}#{p0Id}#{p1Grade}");
			if (configBuffer != null)
			{
				return RegressBonusReward.GetRootAsRegressBonusReward(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Grade", (object)p1Grade));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Grade, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RegressBonusReward rootAsRegressBonusReward = RegressBonusReward.GetRootAsRegressBonusReward(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RegressBonusRewardByIdAndGrade"}#{p0Id}#{p1Grade}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRegressBonusReward;
	}
}
