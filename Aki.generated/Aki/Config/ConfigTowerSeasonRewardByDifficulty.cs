using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerSeasonRewardByDifficulty : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tower.db";

	private const string FILE = "p.爬塔新.xlsx";

	private const string TABLE = "TowerSeasonReward";

	private const string COMMAND = "select BinData from `TowerSeasonReward` where Difficulty = ?";

	private const string KEY_PREFIX = "TowerSeasonRewardByDifficulty";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerSeasonRewardByDifficulty()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tower.db"),
			("文件", "p.爬塔新.xlsx"),
			("表名", "TowerSeasonReward"),
			("语句", "select BinData from `TowerSeasonReward` where Difficulty = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tower.db", "select BinData from `TowerSeasonReward` where Difficulty = ?");
	}

	public static IReadOnlyList<TowerSeasonReward>? GetConfigList(int p0Difficulty, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerSeasonReward> readOnlyList = (IReadOnlyList<TowerSeasonReward>)ConfigCommon.GetConfig($"{"TowerSeasonRewardByDifficulty"}#{p0Difficulty}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Difficulty", (object)p0Difficulty));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Difficulty, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TowerSeasonReward> list = new List<TowerSeasonReward>();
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
			TowerSeasonReward rootAsTowerSeasonReward = TowerSeasonReward.GetRootAsTowerSeasonReward(new ByteBuffer(array));
			list.Add(rootAsTowerSeasonReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TowerSeasonRewardByDifficulty"}#{p0Difficulty}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
