using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRiskHarvestBuffRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_riskharvest.db";

	private const string FILE = "g.割草冒险活动.xlsx";

	private const string TABLE = "RiskHarvestBuffReward";

	private const string COMMAND = "select BinData from `RiskHarvestBuffReward`";

	private const string KEY_PREFIX = "RiskHarvestBuffRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRiskHarvestBuffRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_riskharvest.db"),
			("文件", "g.割草冒险活动.xlsx"),
			("表名", "RiskHarvestBuffReward"),
			("语句", "select BinData from `RiskHarvestBuffReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_riskharvest.db", "select BinData from `RiskHarvestBuffReward`");
	}

	public static IReadOnlyList<RiskHarvestBuffReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RiskHarvestBuffReward> readOnlyList = (IReadOnlyList<RiskHarvestBuffReward>)ConfigCommon.GetConfig("RiskHarvestBuffRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RiskHarvestBuffReward> list = new List<RiskHarvestBuffReward>();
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
			RiskHarvestBuffReward rootAsRiskHarvestBuffReward = RiskHarvestBuffReward.GetRootAsRiskHarvestBuffReward(new ByteBuffer(array));
			list.Add(rootAsRiskHarvestBuffReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RiskHarvestBuffRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
