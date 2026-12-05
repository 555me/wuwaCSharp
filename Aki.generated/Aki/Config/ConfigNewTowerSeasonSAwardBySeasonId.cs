using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewTowerSeasonSAwardBySeasonId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newtower.db";

	private const string FILE = "x.3.0新爬塔.xlsx";

	private const string TABLE = "NewTowerSeasonSAward";

	private const string COMMAND = "select BinData from `NewTowerSeasonSAward` where SeasonId=?";

	private const string KEY_PREFIX = "NewTowerSeasonSAwardBySeasonId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewTowerSeasonSAwardBySeasonId()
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
			("表名", "NewTowerSeasonSAward"),
			("语句", "select BinData from `NewTowerSeasonSAward` where SeasonId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newtower.db", "select BinData from `NewTowerSeasonSAward` where SeasonId=?");
	}

	public static IReadOnlyList<NewTowerSeasonSAward>? GetConfigList(int p0SeasonId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewTowerSeasonSAward> readOnlyList = (IReadOnlyList<NewTowerSeasonSAward>)ConfigCommon.GetConfig($"{"NewTowerSeasonSAwardBySeasonId"}#{p0SeasonId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SeasonId", (object)p0SeasonId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SeasonId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NewTowerSeasonSAward> list = new List<NewTowerSeasonSAward>();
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
			NewTowerSeasonSAward rootAsNewTowerSeasonSAward = NewTowerSeasonSAward.GetRootAsNewTowerSeasonSAward(new ByteBuffer(array));
			list.Add(rootAsNewTowerSeasonSAward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NewTowerSeasonSAwardBySeasonId"}#{p0SeasonId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
