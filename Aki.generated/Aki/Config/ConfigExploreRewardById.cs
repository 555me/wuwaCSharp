using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreRewardById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_progress.db";

	private const string FILE = "t.探索度.xlsx";

	private const string TABLE = "ExploreReward";

	private const string COMMAND = "select BinData from `ExploreReward` where Id=?";

	private const string KEY_PREFIX = "ExploreRewardById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreRewardById()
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
			("语句", "select BinData from `ExploreReward` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_progress.db", "select BinData from `ExploreReward` where Id=?");
	}

	public static ExploreReward? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ExploreRewardById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ExploreReward.GetRootAsExploreReward(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ExploreReward rootAsExploreReward = ExploreReward.GetRootAsExploreReward(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ExploreRewardById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsExploreReward;
	}
}
