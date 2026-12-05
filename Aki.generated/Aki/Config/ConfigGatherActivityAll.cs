using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGatherActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_collectionactivity.db";

	private const string FILE = "s.收集活动.xlsx";

	private const string TABLE = "GatherActivity";

	private const string COMMAND = "select BinData from `GatherActivity`";

	private const string KEY_PREFIX = "GatherActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGatherActivityAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_collectionactivity.db"),
			("文件", "s.收集活动.xlsx"),
			("表名", "GatherActivity"),
			("语句", "select BinData from `GatherActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_collectionactivity.db", "select BinData from `GatherActivity`");
	}

	public static IReadOnlyList<GatherActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GatherActivity> readOnlyList = (IReadOnlyList<GatherActivity>)ConfigCommon.GetConfig("GatherActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GatherActivity> list = new List<GatherActivity>();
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
			GatherActivity rootAsGatherActivity = GatherActivity.GetRootAsGatherActivity(new ByteBuffer(array));
			list.Add(rootAsGatherActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GatherActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
