using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBabelTowerDifficultyByActivityIdAndDifficultyId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_babeltower.db";

	private const string FILE = "b.巴别塔活动.xlsx";

	private const string TABLE = "BabelTowerDifficulty";

	private const string COMMAND = "select BinData from `BabelTowerDifficulty` where ActivityId=? AND DifficultyId=?";

	private const string KEY_PREFIX = "BabelTowerDifficultyByActivityIdAndDifficultyId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBabelTowerDifficultyByActivityIdAndDifficultyId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_babeltower.db"),
			("文件", "b.巴别塔活动.xlsx"),
			("表名", "BabelTowerDifficulty"),
			("语句", "select BinData from `BabelTowerDifficulty` where ActivityId=? AND DifficultyId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_babeltower.db", "select BinData from `BabelTowerDifficulty` where ActivityId=? AND DifficultyId=?");
	}

	public static BabelTowerDifficulty? GetConfig(int p0ActivityId, int p1DifficultyId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BabelTowerDifficultyByActivityIdAndDifficultyId"}#{p0ActivityId}#{p1DifficultyId}");
			if (configBuffer != null)
			{
				return BabelTowerDifficulty.GetRootAsBabelTowerDifficulty(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("DifficultyId", (object)p1DifficultyId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1DifficultyId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BabelTowerDifficulty rootAsBabelTowerDifficulty = BabelTowerDifficulty.GetRootAsBabelTowerDifficulty(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BabelTowerDifficultyByActivityIdAndDifficultyId"}#{p0ActivityId}#{p1DifficultyId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBabelTowerDifficulty;
	}
}
