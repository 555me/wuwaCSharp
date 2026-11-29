using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreRewardByCountry : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_progress.db";

	private const string FILE = "t.探索度.xlsx";

	private const string TABLE = "ExploreReward";

	private const string COMMAND = "select BinData from `ExploreReward` where Country=?";

	private const string KEY_PREFIX = "ExploreRewardByCountry";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreRewardByCountry()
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
			("表名", "ExploreReward"),
			("语句", "select BinData from `ExploreReward` where Country=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_progress.db", "select BinData from `ExploreReward` where Country=?");
	}

	public static IReadOnlyList<ExploreReward>? GetConfigList(int p0Country, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreReward> readOnlyList = (IReadOnlyList<ExploreReward>)ConfigCommon.GetConfig($"{"ExploreRewardByCountry"}#{p0Country}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Country", (object)p0Country));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Country, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ExploreReward> list = new List<ExploreReward>();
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
			ExploreReward rootAsExploreReward = ExploreReward.GetRootAsExploreReward(new ByteBuffer(array));
			list.Add(rootAsExploreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ExploreRewardByCountry"}#{p0Country}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
