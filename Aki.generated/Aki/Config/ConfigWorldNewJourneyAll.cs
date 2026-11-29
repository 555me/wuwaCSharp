using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWorldNewJourneyAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_worldnewjourney.db";

	private const string FILE = "m.鸣域新程活动.xlsx";

	private const string TABLE = "WorldNewJourney";

	private const string COMMAND = "select BinData from `WorldNewJourney`";

	private const string KEY_PREFIX = "WorldNewJourneyAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWorldNewJourneyAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_worldnewjourney.db"),
			("文件", "m.鸣域新程活动.xlsx"),
			("表名", "WorldNewJourney"),
			("语句", "select BinData from `WorldNewJourney`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_worldnewjourney.db", "select BinData from `WorldNewJourney`");
	}

	public static IReadOnlyList<WorldNewJourney>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WorldNewJourney> readOnlyList = (IReadOnlyList<WorldNewJourney>)ConfigCommon.GetConfig("WorldNewJourneyAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WorldNewJourney> list = new List<WorldNewJourney>();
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
			WorldNewJourney rootAsWorldNewJourney = WorldNewJourney.GetRootAsWorldNewJourney(new ByteBuffer(array));
			list.Add(rootAsWorldNewJourney);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WorldNewJourneyAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
