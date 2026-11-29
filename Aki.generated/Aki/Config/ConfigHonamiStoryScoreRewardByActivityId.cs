using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryScoreRewardByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波物语活动奖励.xlsx";

	private const string TABLE = "HonamiStoryScoreReward";

	private const string COMMAND = "select BinData from `HonamiStoryScoreReward` where ActivityId=?";

	private const string KEY_PREFIX = "HonamiStoryScoreRewardByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryScoreRewardByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波物语活动奖励.xlsx"),
			("表名", "HonamiStoryScoreReward"),
			("语句", "select BinData from `HonamiStoryScoreReward` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryScoreReward` where ActivityId=?");
	}

	public static IReadOnlyList<HonamiStoryScoreReward>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryScoreReward> readOnlyList = (IReadOnlyList<HonamiStoryScoreReward>)ConfigCommon.GetConfig($"{"HonamiStoryScoreRewardByActivityId"}#{p0ActivityId}");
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
		List<HonamiStoryScoreReward> list = new List<HonamiStoryScoreReward>();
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
			HonamiStoryScoreReward rootAsHonamiStoryScoreReward = HonamiStoryScoreReward.GetRootAsHonamiStoryScoreReward(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryScoreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HonamiStoryScoreRewardByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
