using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreRouletteAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_skill.db";

	private const string FILE = "t.探索工具.xlsx";

	private const string TABLE = "ExploreRoulette";

	private const string COMMAND = "select BinData from `ExploreRoulette`";

	private const string KEY_PREFIX = "ExploreRouletteAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreRouletteAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_explore_skill.db"),
			("文件", "t.探索工具.xlsx"),
			("表名", "ExploreRoulette"),
			("语句", "select BinData from `ExploreRoulette`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_skill.db", "select BinData from `ExploreRoulette`");
	}

	public static IReadOnlyList<ExploreRoulette>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreRoulette> readOnlyList = (IReadOnlyList<ExploreRoulette>)ConfigCommon.GetConfig("ExploreRouletteAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExploreRoulette> list = new List<ExploreRoulette>();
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
			ExploreRoulette rootAsExploreRoulette = ExploreRoulette.GetRootAsExploreRoulette(new ByteBuffer(array));
			list.Add(rootAsExploreRoulette);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExploreRouletteAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
