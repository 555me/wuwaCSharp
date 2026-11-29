using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTimePointRewardActivityByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_timepointrewardactivity.db";

	private const string FILE = "d.定点奖励领取活动.xlsx";

	private const string TABLE = "TimePointRewardActivity";

	private const string COMMAND = "select BinData from `TimePointRewardActivity` where ActivityId = ?";

	private const string KEY_PREFIX = "TimePointRewardActivityByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTimePointRewardActivityByActivityId()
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
			("表名", "TimePointRewardActivity"),
			("语句", "select BinData from `TimePointRewardActivity` where ActivityId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_timepointrewardactivity.db", "select BinData from `TimePointRewardActivity` where ActivityId = ?");
	}

	public static IReadOnlyList<TimePointRewardActivity>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TimePointRewardActivity> readOnlyList = (IReadOnlyList<TimePointRewardActivity>)ConfigCommon.GetConfig($"{"TimePointRewardActivityByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TimePointRewardActivity> list = new List<TimePointRewardActivity>();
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
			TimePointRewardActivity rootAsTimePointRewardActivity = TimePointRewardActivity.GetRootAsTimePointRewardActivity(new ByteBuffer(array));
			list.Add(rootAsTimePointRewardActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TimePointRewardActivityByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
