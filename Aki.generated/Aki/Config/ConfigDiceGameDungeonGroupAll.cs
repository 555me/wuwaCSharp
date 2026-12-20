using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameDungeonGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_局内.xlsx";

	private const string TABLE = "DiceGameDungeonGroup";

	private const string COMMAND = "select BinData from `DiceGameDungeonGroup`";

	private const string KEY_PREFIX = "DiceGameDungeonGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameDungeonGroupAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dicegame.db"),
			("文件", "t.骰子玩法_局内.xlsx"),
			("表名", "DiceGameDungeonGroup"),
			("语句", "select BinData from `DiceGameDungeonGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameDungeonGroup`");
	}

	public static IReadOnlyList<DiceGameDungeonGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGameDungeonGroup> readOnlyList = (IReadOnlyList<DiceGameDungeonGroup>)ConfigCommon.GetConfig("DiceGameDungeonGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DiceGameDungeonGroup> list = new List<DiceGameDungeonGroup>();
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
			DiceGameDungeonGroup rootAsDiceGameDungeonGroup = DiceGameDungeonGroup.GetRootAsDiceGameDungeonGroup(new ByteBuffer(array));
			list.Add(rootAsDiceGameDungeonGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DiceGameDungeonGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
