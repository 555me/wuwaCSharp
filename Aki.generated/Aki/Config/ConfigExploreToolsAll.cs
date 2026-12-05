using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreToolsAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_skill.db";

	private const string FILE = "t.探索工具.xlsx";

	private const string TABLE = "ExploreTools";

	private const string COMMAND = "select BinData from `ExploreTools`";

	private const string KEY_PREFIX = "ExploreToolsAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreToolsAll()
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
			("表名", "ExploreTools"),
			("语句", "select BinData from `ExploreTools`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_skill.db", "select BinData from `ExploreTools`");
	}

	public static IReadOnlyList<ExploreTools>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreTools> readOnlyList = (IReadOnlyList<ExploreTools>)ConfigCommon.GetConfig("ExploreToolsAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExploreTools> list = new List<ExploreTools>();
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
			ExploreTools rootAsExploreTools = ExploreTools.GetRootAsExploreTools(new ByteBuffer(array));
			list.Add(rootAsExploreTools);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExploreToolsAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
