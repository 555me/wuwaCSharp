using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRiskHarvestBuffGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_riskharvest.db";

	private const string FILE = "g.割草冒险活动.xlsx";

	private const string TABLE = "RiskHarvestBuffGroup";

	private const string COMMAND = "select BinData from `RiskHarvestBuffGroup`";

	private const string KEY_PREFIX = "RiskHarvestBuffGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRiskHarvestBuffGroupAll()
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
			("语句", "select BinData from `RiskHarvestBuffGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_riskharvest.db", "select BinData from `RiskHarvestBuffGroup`");
	}

	public static IReadOnlyList<RiskHarvestBuffGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RiskHarvestBuffGroup> readOnlyList = (IReadOnlyList<RiskHarvestBuffGroup>)ConfigCommon.GetConfig("RiskHarvestBuffGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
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
			ConfigCommon.SaveConfig("RiskHarvestBuffGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
