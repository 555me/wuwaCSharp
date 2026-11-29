using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainlineRewardActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mainlinerewardactivity.db";

	private const string FILE = "z.主线奖励活动.xlsx";

	private const string TABLE = "MainlineRewardActivity";

	private const string COMMAND = "select BinData from `MainlineRewardActivity`";

	private const string KEY_PREFIX = "MainlineRewardActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainlineRewardActivityAll()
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
			("表名", "MainlineRewardActivity"),
			("语句", "select BinData from `MainlineRewardActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mainlinerewardactivity.db", "select BinData from `MainlineRewardActivity`");
	}

	public static IReadOnlyList<MainlineRewardActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MainlineRewardActivity> readOnlyList = (IReadOnlyList<MainlineRewardActivity>)ConfigCommon.GetConfig("MainlineRewardActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MainlineRewardActivity> list = new List<MainlineRewardActivity>();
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
			MainlineRewardActivity rootAsMainlineRewardActivity = MainlineRewardActivity.GetRootAsMainlineRewardActivity(new ByteBuffer(array));
			list.Add(rootAsMainlineRewardActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MainlineRewardActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
