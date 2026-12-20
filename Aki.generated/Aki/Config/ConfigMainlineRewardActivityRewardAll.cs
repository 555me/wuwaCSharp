using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainlineRewardActivityRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mainlinerewardactivity.db";

	private const string FILE = "z.主线奖励活动.xlsx";

	private const string TABLE = "MainlineRewardActivityReward";

	private const string COMMAND = "select BinData from `MainlineRewardActivityReward`";

	private const string KEY_PREFIX = "MainlineRewardActivityRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainlineRewardActivityRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mainlinerewardactivity.db"),
			("文件", "z.主线奖励活动.xlsx"),
			("表名", "MainlineRewardActivityReward"),
			("语句", "select BinData from `MainlineRewardActivityReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mainlinerewardactivity.db", "select BinData from `MainlineRewardActivityReward`");
	}

	public static IReadOnlyList<MainlineRewardActivityReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MainlineRewardActivityReward> readOnlyList = (IReadOnlyList<MainlineRewardActivityReward>)ConfigCommon.GetConfig("MainlineRewardActivityRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MainlineRewardActivityReward> list = new List<MainlineRewardActivityReward>();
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
			MainlineRewardActivityReward rootAsMainlineRewardActivityReward = MainlineRewardActivityReward.GetRootAsMainlineRewardActivityReward(new ByteBuffer(array));
			list.Add(rootAsMainlineRewardActivityReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MainlineRewardActivityRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
