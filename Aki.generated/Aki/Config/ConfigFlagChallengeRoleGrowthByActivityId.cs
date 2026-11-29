using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlagChallengeRoleGrowthByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flagchallenge.db";

	private const string FILE = "c.插旗活动局内.xlsx";

	private const string TABLE = "FlagChallengeRoleGrowth";

	private const string COMMAND = "select BinData from `FlagChallengeRoleGrowth` where ActivityId=?";

	private const string KEY_PREFIX = "FlagChallengeRoleGrowthByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlagChallengeRoleGrowthByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flagchallenge.db"),
			("文件", "c.插旗活动局内.xlsx"),
			("表名", "FlagChallengeRoleGrowth"),
			("语句", "select BinData from `FlagChallengeRoleGrowth` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flagchallenge.db", "select BinData from `FlagChallengeRoleGrowth` where ActivityId=?");
	}

	public static IReadOnlyList<FlagChallengeRoleGrowth>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FlagChallengeRoleGrowth> readOnlyList = (IReadOnlyList<FlagChallengeRoleGrowth>)ConfigCommon.GetConfig($"{"FlagChallengeRoleGrowthByActivityId"}#{p0ActivityId}");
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
		List<FlagChallengeRoleGrowth> list = new List<FlagChallengeRoleGrowth>();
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
			FlagChallengeRoleGrowth rootAsFlagChallengeRoleGrowth = FlagChallengeRoleGrowth.GetRootAsFlagChallengeRoleGrowth(new ByteBuffer(array));
			list.Add(rootAsFlagChallengeRoleGrowth);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FlagChallengeRoleGrowthByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
