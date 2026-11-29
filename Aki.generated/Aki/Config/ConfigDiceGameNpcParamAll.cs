using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameNpcParamAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_局外.xlsx";

	private const string TABLE = "DiceGameNpcParam";

	private const string COMMAND = "select BinData from `DiceGameNpcParam`";

	private const string KEY_PREFIX = "DiceGameNpcParamAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameNpcParamAll()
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
			("表名", "DiceGameNpcParam"),
			("语句", "select BinData from `DiceGameNpcParam`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameNpcParam`");
	}

	public static IReadOnlyList<DiceGameNpcParam>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGameNpcParam> readOnlyList = (IReadOnlyList<DiceGameNpcParam>)ConfigCommon.GetConfig("DiceGameNpcParamAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DiceGameNpcParam> list = new List<DiceGameNpcParam>();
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
			DiceGameNpcParam rootAsDiceGameNpcParam = DiceGameNpcParam.GetRootAsDiceGameNpcParam(new ByteBuffer(array));
			list.Add(rootAsDiceGameNpcParam);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DiceGameNpcParamAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
