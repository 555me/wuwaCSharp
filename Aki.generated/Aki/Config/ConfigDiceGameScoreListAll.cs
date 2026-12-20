using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameScoreListAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_牌型.xlsx";

	private const string TABLE = "DiceGameScoreList";

	private const string COMMAND = "select BinData from `DiceGameScoreList`";

	private const string KEY_PREFIX = "DiceGameScoreListAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameScoreListAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dicegame.db"),
			("文件", "t.骰子玩法_牌型.xlsx"),
			("表名", "DiceGameScoreList"),
			("语句", "select BinData from `DiceGameScoreList`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameScoreList`");
	}

	public static IReadOnlyList<DiceGameScoreList>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGameScoreList> readOnlyList = (IReadOnlyList<DiceGameScoreList>)ConfigCommon.GetConfig("DiceGameScoreListAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DiceGameScoreList> list = new List<DiceGameScoreList>();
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
			DiceGameScoreList rootAsDiceGameScoreList = DiceGameScoreList.GetRootAsDiceGameScoreList(new ByteBuffer(array));
			list.Add(rootAsDiceGameScoreList);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DiceGameScoreListAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
