using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSlashAndTowerRewardByBelongToSeason : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shiptower.db";

	private const string FILE = "g.割草爬塔常驻.xlsx";

	private const string TABLE = "SlashAndTowerReward";

	private const string COMMAND = "select BinData from `SlashAndTowerReward` where BelongToSeason=?";

	private const string KEY_PREFIX = "SlashAndTowerRewardByBelongToSeason";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSlashAndTowerRewardByBelongToSeason()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_shiptower.db"),
			("文件", "g.割草爬塔常驻.xlsx"),
			("表名", "SlashAndTowerReward"),
			("语句", "select BinData from `SlashAndTowerReward` where BelongToSeason=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shiptower.db", "select BinData from `SlashAndTowerReward` where BelongToSeason=?");
	}

	public static IReadOnlyList<SlashAndTowerReward>? GetConfigList(int p0BelongToSeason, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SlashAndTowerReward> readOnlyList = (IReadOnlyList<SlashAndTowerReward>)ConfigCommon.GetConfig($"{"SlashAndTowerRewardByBelongToSeason"}#{p0BelongToSeason}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BelongToSeason", (object)p0BelongToSeason));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BelongToSeason, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SlashAndTowerReward> list = new List<SlashAndTowerReward>();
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
			SlashAndTowerReward rootAsSlashAndTowerReward = SlashAndTowerReward.GetRootAsSlashAndTowerReward(new ByteBuffer(array));
			list.Add(rootAsSlashAndTowerReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SlashAndTowerRewardByBelongToSeason"}#{p0BelongToSeason}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
