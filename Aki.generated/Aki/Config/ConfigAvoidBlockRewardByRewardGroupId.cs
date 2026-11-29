using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAvoidBlockRewardByRewardGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_avoidblock.db";

	private const string FILE = "d.躲避方块.xlsx";

	private const string TABLE = "AvoidBlockReward";

	private const string COMMAND = "select BinData from `AvoidBlockReward` where RewardGroupId=?";

	private const string KEY_PREFIX = "AvoidBlockRewardByRewardGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAvoidBlockRewardByRewardGroupId()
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
			("语句", "select BinData from `AvoidBlockReward` where RewardGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_avoidblock.db", "select BinData from `AvoidBlockReward` where RewardGroupId=?");
	}

	public static IReadOnlyList<AvoidBlockReward>? GetConfigList(int p0RewardGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AvoidBlockReward> readOnlyList = (IReadOnlyList<AvoidBlockReward>)ConfigCommon.GetConfig($"{"AvoidBlockRewardByRewardGroupId"}#{p0RewardGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RewardGroupId", (object)p0RewardGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RewardGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AvoidBlockReward> list = new List<AvoidBlockReward>();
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
			AvoidBlockReward rootAsAvoidBlockReward = AvoidBlockReward.GetRootAsAvoidBlockReward(new ByteBuffer(array));
			list.Add(rootAsAvoidBlockReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AvoidBlockRewardByRewardGroupId"}#{p0RewardGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
