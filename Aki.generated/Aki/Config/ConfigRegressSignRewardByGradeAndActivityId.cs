using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressSignRewardByGradeAndActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressSignReward";

	private const string COMMAND = "select BinData from `RegressSignReward` where Grade=? And ActivityId = ?";

	private const string KEY_PREFIX = "RegressSignRewardByGradeAndActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressSignRewardByGradeAndActivityId()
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
			("表名", "RegressSignReward"),
			("语句", "select BinData from `RegressSignReward` where Grade=? And ActivityId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressSignReward` where Grade=? And ActivityId = ?");
	}

	public static IReadOnlyList<RegressSignReward>? GetConfigList(int p0Grade, int p1ActivityId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RegressSignReward> readOnlyList = (IReadOnlyList<RegressSignReward>)ConfigCommon.GetConfig($"{"RegressSignRewardByGradeAndActivityId"}#{p0Grade}#{p1ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Grade", (object)p0Grade));
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p1ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Grade, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RegressSignReward> list = new List<RegressSignReward>();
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
			RegressSignReward rootAsRegressSignReward = RegressSignReward.GetRootAsRegressSignReward(new ByteBuffer(array));
			list.Add(rootAsRegressSignReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RegressSignRewardByGradeAndActivityId"}#{p0Grade}#{p1ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
