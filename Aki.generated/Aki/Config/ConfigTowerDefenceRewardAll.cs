using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefenceRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefenceReward";

	private const string COMMAND = "select BinData from `TowerDefenceReward`";

	private const string KEY_PREFIX = "TowerDefenceRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefenceRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_towerdefense.db"),
			("文件", "l.联机塔防活动.xlsx"),
			("表名", "TowerDefenceReward"),
			("语句", "select BinData from `TowerDefenceReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefenceReward`");
	}

	public static IReadOnlyList<TowerDefenceReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerDefenceReward> readOnlyList = (IReadOnlyList<TowerDefenceReward>)ConfigCommon.GetConfig("TowerDefenceRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TowerDefenceReward> list = new List<TowerDefenceReward>();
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
			TowerDefenceReward rootAsTowerDefenceReward = TowerDefenceReward.GetRootAsTowerDefenceReward(new ByteBuffer(array));
			list.Add(rootAsTowerDefenceReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TowerDefenceRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
