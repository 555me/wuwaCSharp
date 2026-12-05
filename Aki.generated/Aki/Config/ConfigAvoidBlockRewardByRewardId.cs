using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAvoidBlockRewardByRewardId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_avoidblock.db";

	private const string FILE = "d.躲避方块.xlsx";

	private const string TABLE = "AvoidBlockReward";

	private const string COMMAND = "select BinData from `AvoidBlockReward` where RewardId=?";

	private const string KEY_PREFIX = "AvoidBlockRewardByRewardId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAvoidBlockRewardByRewardId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_avoidblock.db"),
			("文件", "d.躲避方块.xlsx"),
			("表名", "AvoidBlockReward"),
			("语句", "select BinData from `AvoidBlockReward` where RewardId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_avoidblock.db", "select BinData from `AvoidBlockReward` where RewardId=?");
	}

	public static AvoidBlockReward? GetConfig(int p0RewardId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AvoidBlockRewardByRewardId"}#{p0RewardId}");
			if (configBuffer != null)
			{
				return AvoidBlockReward.GetRootAsAvoidBlockReward(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RewardId", (object)p0RewardId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RewardId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AvoidBlockReward rootAsAvoidBlockReward = AvoidBlockReward.GetRootAsAvoidBlockReward(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AvoidBlockRewardByRewardId"}#{p0RewardId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAvoidBlockReward;
	}
}
