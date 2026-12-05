using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrapDefenseMonsterRiskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trapdefense.db";

	private const string FILE = "x.陷阱塔防活动_怪物.xlsx";

	private const string TABLE = "TrapDefenseMonsterRisk";

	private const string COMMAND = "select BinData from `TrapDefenseMonsterRisk`";

	private const string KEY_PREFIX = "TrapDefenseMonsterRiskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrapDefenseMonsterRiskAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trapdefense.db"),
			("文件", "x.陷阱塔防活动_怪物.xlsx"),
			("表名", "TrapDefenseMonsterRisk"),
			("语句", "select BinData from `TrapDefenseMonsterRisk`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trapdefense.db", "select BinData from `TrapDefenseMonsterRisk`");
	}

	public static IReadOnlyList<TrapDefenseMonsterRisk>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrapDefenseMonsterRisk> readOnlyList = (IReadOnlyList<TrapDefenseMonsterRisk>)ConfigCommon.GetConfig("TrapDefenseMonsterRiskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TrapDefenseMonsterRisk> list = new List<TrapDefenseMonsterRisk>();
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
			TrapDefenseMonsterRisk rootAsTrapDefenseMonsterRisk = TrapDefenseMonsterRisk.GetRootAsTrapDefenseMonsterRisk(new ByteBuffer(array));
			list.Add(rootAsTrapDefenseMonsterRisk);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TrapDefenseMonsterRiskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
