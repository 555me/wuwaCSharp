using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpringFestivalScoreRewardByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_spring26.db";

	private const string FILE = "c.3.1春节活动外围.xlsx";

	private const string TABLE = "SpringFestivalScoreReward";

	private const string COMMAND = "select BinData from `SpringFestivalScoreReward` where Activity=?";

	private const string KEY_PREFIX = "SpringFestivalScoreRewardByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpringFestivalScoreRewardByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_spring26.db"),
			("文件", "c.3.1春节活动外围.xlsx"),
			("表名", "SpringFestivalScoreReward"),
			("语句", "select BinData from `SpringFestivalScoreReward` where Activity=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_spring26.db", "select BinData from `SpringFestivalScoreReward` where Activity=?");
	}

	public static IReadOnlyList<SpringFestivalScoreReward>? GetConfigList(int p0Activity, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpringFestivalScoreReward> readOnlyList = (IReadOnlyList<SpringFestivalScoreReward>)ConfigCommon.GetConfig($"{"SpringFestivalScoreRewardByActivityId"}#{p0Activity}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Activity", (object)p0Activity));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Activity, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SpringFestivalScoreReward> list = new List<SpringFestivalScoreReward>();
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
			SpringFestivalScoreReward rootAsSpringFestivalScoreReward = SpringFestivalScoreReward.GetRootAsSpringFestivalScoreReward(new ByteBuffer(array));
			list.Add(rootAsSpringFestivalScoreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SpringFestivalScoreRewardByActivityId"}#{p0Activity}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
