using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewTowerScoreRewardByLevelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newtower.db";

	private const string FILE = "x.3.0新爬塔.xlsx";

	private const string TABLE = "NewTowerScoreReward";

	private const string COMMAND = "select BinData from `NewTowerScoreReward` where Level=?";

	private const string KEY_PREFIX = "NewTowerScoreRewardByLevelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewTowerScoreRewardByLevelId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newtower.db"),
			("文件", "x.3.0新爬塔.xlsx"),
			("表名", "NewTowerScoreReward"),
			("语句", "select BinData from `NewTowerScoreReward` where Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newtower.db", "select BinData from `NewTowerScoreReward` where Level=?");
	}

	public static IReadOnlyList<NewTowerScoreReward>? GetConfigList(int p0Level, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewTowerScoreReward> readOnlyList = (IReadOnlyList<NewTowerScoreReward>)ConfigCommon.GetConfig($"{"NewTowerScoreRewardByLevelId"}#{p0Level}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NewTowerScoreReward> list = new List<NewTowerScoreReward>();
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
			NewTowerScoreReward rootAsNewTowerScoreReward = NewTowerScoreReward.GetRootAsNewTowerScoreReward(new ByteBuffer(array));
			list.Add(rootAsNewTowerScoreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NewTowerScoreRewardByLevelId"}#{p0Level}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
