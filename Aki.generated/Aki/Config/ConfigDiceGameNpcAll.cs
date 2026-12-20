using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameNpcAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_局外.xlsx";

	private const string TABLE = "DiceGameNpc";

	private const string COMMAND = "select BinData from `DiceGameNpc`";

	private const string KEY_PREFIX = "DiceGameNpcAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameNpcAll()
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
			("表名", "DiceGameNpc"),
			("语句", "select BinData from `DiceGameNpc`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameNpc`");
	}

	public static IReadOnlyList<DiceGameNpc>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGameNpc> readOnlyList = (IReadOnlyList<DiceGameNpc>)ConfigCommon.GetConfig("DiceGameNpcAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DiceGameNpc> list = new List<DiceGameNpc>();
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
			DiceGameNpc rootAsDiceGameNpc = DiceGameNpc.GetRootAsDiceGameNpc(new ByteBuffer(array));
			list.Add(rootAsDiceGameNpc);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DiceGameNpcAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
