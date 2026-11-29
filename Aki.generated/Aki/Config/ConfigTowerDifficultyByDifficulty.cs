using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDifficultyByDifficulty : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tower.db";

	private const string FILE = "p.爬塔新.xlsx";

	private const string TABLE = "TowerDifficulty";

	private const string COMMAND = "select BinData from `TowerDifficulty` where Difficulty = ?";

	private const string KEY_PREFIX = "TowerDifficultyByDifficulty";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDifficultyByDifficulty()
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
			("表名", "TowerDifficulty"),
			("语句", "select BinData from `TowerDifficulty` where Difficulty = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tower.db", "select BinData from `TowerDifficulty` where Difficulty = ?");
	}

	public static TowerDifficulty? GetConfig(int p0Difficulty, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TowerDifficultyByDifficulty"}#{p0Difficulty}");
			if (configBuffer != null)
			{
				return TowerDifficulty.GetRootAsTowerDifficulty(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Difficulty", (object)p0Difficulty));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Difficulty, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TowerDifficulty rootAsTowerDifficulty = TowerDifficulty.GetRootAsTowerDifficulty(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TowerDifficultyByDifficulty"}#{p0Difficulty}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTowerDifficulty;
	}
}
