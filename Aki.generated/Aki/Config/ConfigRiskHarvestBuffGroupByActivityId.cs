using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRiskHarvestBuffGroupByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_riskharvest.db";

	private const string FILE = "g.割草冒险活动.xlsx";

	private const string TABLE = "RiskHarvestBuffGroup";

	private const string COMMAND = "select BinData from `RiskHarvestBuffGroup` where ActivityId = ?";

	private const string KEY_PREFIX = "RiskHarvestBuffGroupByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRiskHarvestBuffGroupByActivityId()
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
			("表名", "RiskHarvestBuffGroup"),
			("语句", "select BinData from `RiskHarvestBuffGroup` where ActivityId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_riskharvest.db", "select BinData from `RiskHarvestBuffGroup` where ActivityId = ?");
	}

	public static IReadOnlyList<RiskHarvestBuffGroup>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RiskHarvestBuffGroup> readOnlyList = (IReadOnlyList<RiskHarvestBuffGroup>)ConfigCommon.GetConfig($"{"RiskHarvestBuffGroupByActivityId"}#{p0ActivityId}");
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
		List<RiskHarvestBuffGroup> list = new List<RiskHarvestBuffGroup>();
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
			RiskHarvestBuffGroup rootAsRiskHarvestBuffGroup = RiskHarvestBuffGroup.GetRootAsRiskHarvestBuffGroup(new ByteBuffer(array));
			list.Add(rootAsRiskHarvestBuffGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RiskHarvestBuffGroupByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
