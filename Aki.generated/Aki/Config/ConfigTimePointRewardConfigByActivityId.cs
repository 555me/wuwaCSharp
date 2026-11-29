using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTimePointRewardConfigByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_timepointrewardactivity.db";

	private const string FILE = "d.定点奖励领取活动.xlsx";

	private const string TABLE = "TimePointRewardConfig";

	private const string COMMAND = "select BinData from `TimePointRewardConfig` where ActivityId = ?";

	private const string KEY_PREFIX = "TimePointRewardConfigByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTimePointRewardConfigByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_timepointrewardactivity.db"),
			("文件", "d.定点奖励领取活动.xlsx"),
			("表名", "TimePointRewardConfig"),
			("语句", "select BinData from `TimePointRewardConfig` where ActivityId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_timepointrewardactivity.db", "select BinData from `TimePointRewardConfig` where ActivityId = ?");
	}

	public static TimePointRewardConfig? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TimePointRewardConfigByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return TimePointRewardConfig.GetRootAsTimePointRewardConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TimePointRewardConfig rootAsTimePointRewardConfig = TimePointRewardConfig.GetRootAsTimePointRewardConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TimePointRewardConfigByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTimePointRewardConfig;
	}
}
