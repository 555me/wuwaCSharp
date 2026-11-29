using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreProgressRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_progress.db";

	private const string FILE = "t.探索度.xlsx";

	private const string TABLE = "ExploreProgressReward";

	private const string COMMAND = "select BinData from `ExploreProgressReward`";

	private const string KEY_PREFIX = "ExploreProgressRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreProgressRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_explore_progress.db"),
			("文件", "t.探索度.xlsx"),
			("表名", "ExploreProgressReward"),
			("语句", "select BinData from `ExploreProgressReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_progress.db", "select BinData from `ExploreProgressReward`");
	}

	public static IReadOnlyList<ExploreProgressReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreProgressReward> readOnlyList = (IReadOnlyList<ExploreProgressReward>)ConfigCommon.GetConfig("ExploreProgressRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExploreProgressReward> list = new List<ExploreProgressReward>();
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
			ExploreProgressReward rootAsExploreProgressReward = ExploreProgressReward.GetRootAsExploreProgressReward(new ByteBuffer(array));
			list.Add(rootAsExploreProgressReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExploreProgressRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
