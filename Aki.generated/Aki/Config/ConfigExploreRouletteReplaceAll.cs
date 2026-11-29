using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreRouletteReplaceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_skill.db";

	private const string FILE = "t.探索工具.xlsx";

	private const string TABLE = "ExploreRouletteReplace";

	private const string COMMAND = "select BinData from `ExploreRouletteReplace`";

	private const string KEY_PREFIX = "ExploreRouletteReplaceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreRouletteReplaceAll()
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
			("表名", "ExploreRouletteReplace"),
			("语句", "select BinData from `ExploreRouletteReplace`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_skill.db", "select BinData from `ExploreRouletteReplace`");
	}

	public static IReadOnlyList<ExploreRouletteReplace>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreRouletteReplace> readOnlyList = (IReadOnlyList<ExploreRouletteReplace>)ConfigCommon.GetConfig("ExploreRouletteReplaceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExploreRouletteReplace> list = new List<ExploreRouletteReplace>();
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
			ExploreRouletteReplace rootAsExploreRouletteReplace = ExploreRouletteReplace.GetRootAsExploreRouletteReplace(new ByteBuffer(array));
			list.Add(rootAsExploreRouletteReplace);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExploreRouletteReplaceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
