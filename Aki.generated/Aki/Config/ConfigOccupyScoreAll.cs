using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigOccupyScoreAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moraleplay.db";

	private const string FILE = "c.插旗玩法.xlsx";

	private const string TABLE = "OccupyScore";

	private const string COMMAND = "select BinData from `OccupyScore`";

	private const string KEY_PREFIX = "OccupyScoreAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigOccupyScoreAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moraleplay.db"),
			("文件", "c.插旗玩法.xlsx"),
			("表名", "OccupyScore"),
			("语句", "select BinData from `OccupyScore`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moraleplay.db", "select BinData from `OccupyScore`");
	}

	public static IReadOnlyList<OccupyScore>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<OccupyScore> readOnlyList = (IReadOnlyList<OccupyScore>)ConfigCommon.GetConfig("OccupyScoreAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<OccupyScore> list = new List<OccupyScore>();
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
			OccupyScore rootAsOccupyScore = OccupyScore.GetRootAsOccupyScore(new ByteBuffer(array));
			list.Add(rootAsOccupyScore);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("OccupyScoreAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
