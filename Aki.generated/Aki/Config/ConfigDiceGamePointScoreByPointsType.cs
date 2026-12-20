using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGamePointScoreByPointsType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_牌型.xlsx";

	private const string TABLE = "DiceGamePointScore";

	private const string COMMAND = "select BinData from `DiceGamePointScore` where PointsType=?";

	private const string KEY_PREFIX = "DiceGamePointScoreByPointsType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGamePointScoreByPointsType()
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
			("表名", "DiceGamePointScore"),
			("语句", "select BinData from `DiceGamePointScore` where PointsType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGamePointScore` where PointsType=?");
	}

	public static IReadOnlyList<DiceGamePointScore>? GetConfigList(int p0PointsType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DiceGamePointScore> readOnlyList = (IReadOnlyList<DiceGamePointScore>)ConfigCommon.GetConfig($"{"DiceGamePointScoreByPointsType"}#{p0PointsType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PointsType", (object)p0PointsType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PointsType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DiceGamePointScore> list = new List<DiceGamePointScore>();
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
			DiceGamePointScore rootAsDiceGamePointScore = DiceGamePointScore.GetRootAsDiceGamePointScore(new ByteBuffer(array));
			list.Add(rootAsDiceGamePointScore);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DiceGamePointScoreByPointsType"}#{p0PointsType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
