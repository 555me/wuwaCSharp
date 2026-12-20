using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameCoreBadgeLevelByCoreBadgeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_局外.xlsx";

	private const string TABLE = "DiceGameCoreBadgeLevel";

	private const string COMMAND = "select BinData from `DiceGameCoreBadgeLevel` where CoreBadgeId=?";

	private const string KEY_PREFIX = "DiceGameCoreBadgeLevelByCoreBadgeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameCoreBadgeLevelByCoreBadgeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dicegame.db"),
			("文件", "t.骰子玩法_局外.xlsx"),
			("表名", "DiceGameCoreBadgeLevel"),
			("语句", "select BinData from `DiceGameCoreBadgeLevel` where CoreBadgeId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameCoreBadgeLevel` where CoreBadgeId=?");
	}

	public static IReadOnlyList<DiceGameCoreBadgeLevel>? GetConfigList(int p0CoreBadgeId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGameCoreBadgeLevel> readOnlyList = (IReadOnlyList<DiceGameCoreBadgeLevel>)ConfigCommon.GetConfig($"{"DiceGameCoreBadgeLevelByCoreBadgeId"}#{p0CoreBadgeId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CoreBadgeId", (object)p0CoreBadgeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CoreBadgeId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DiceGameCoreBadgeLevel> list = new List<DiceGameCoreBadgeLevel>();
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
			DiceGameCoreBadgeLevel rootAsDiceGameCoreBadgeLevel = DiceGameCoreBadgeLevel.GetRootAsDiceGameCoreBadgeLevel(new ByteBuffer(array));
			list.Add(rootAsDiceGameCoreBadgeLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DiceGameCoreBadgeLevelByCoreBadgeId"}#{p0CoreBadgeId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
