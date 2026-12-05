using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExploreProgressAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_explore_progress.db";

	private const string FILE = "t.探索度.xlsx";

	private const string TABLE = "ExploreProgress";

	private const string COMMAND = "select BinData from `ExploreProgress`";

	private const string KEY_PREFIX = "ExploreProgressAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExploreProgressAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_explore_progress.db"),
			("文件", "t.探索度.xlsx"),
			("表名", "ExploreProgress"),
			("语句", "select BinData from `ExploreProgress`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_explore_progress.db", "select BinData from `ExploreProgress`");
	}

	public static IReadOnlyList<ExploreProgress>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExploreProgress> readOnlyList = (IReadOnlyList<ExploreProgress>)ConfigCommon.GetConfig("ExploreProgressAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExploreProgress> list = new List<ExploreProgress>();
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
			ExploreProgress rootAsExploreProgress = ExploreProgress.GetRootAsExploreProgress(new ByteBuffer(array));
			list.Add(rootAsExploreProgress);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExploreProgressAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
