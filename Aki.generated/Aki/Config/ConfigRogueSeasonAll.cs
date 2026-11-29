using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueSeasonAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rogue.db";

	private const string FILE = "r.肉鸽.xlsx";

	private const string TABLE = "RogueSeason";

	private const string COMMAND = "select BinData from `RogueSeason`";

	private const string KEY_PREFIX = "RogueSeasonAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueSeasonAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rogue.db"),
			("文件", "r.肉鸽.xlsx"),
			("表名", "RogueSeason"),
			("语句", "select BinData from `RogueSeason`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rogue.db", "select BinData from `RogueSeason`");
	}

	public static IReadOnlyList<RogueSeason>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueSeason> readOnlyList = (IReadOnlyList<RogueSeason>)ConfigCommon.GetConfig("RogueSeasonAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueSeason> list = new List<RogueSeason>();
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
			RogueSeason rootAsRogueSeason = RogueSeason.GetRootAsRogueSeason(new ByteBuffer(array));
			list.Add(rootAsRogueSeason);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueSeasonAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
