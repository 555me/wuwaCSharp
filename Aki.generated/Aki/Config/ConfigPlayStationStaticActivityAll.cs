using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlayStationStaticActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_quest.db";

	private const string FILE = "r.任务.xlsx";

	private const string TABLE = "PlayStationStaticActivity";

	private const string COMMAND = "select BinData from `PlayStationStaticActivity`";

	private const string KEY_PREFIX = "PlayStationStaticActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlayStationStaticActivityAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_quest.db"),
			("文件", "r.任务.xlsx"),
			("表名", "PlayStationStaticActivity"),
			("语句", "select BinData from `PlayStationStaticActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_quest.db", "select BinData from `PlayStationStaticActivity`");
	}

	public static IReadOnlyList<PlayStationStaticActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PlayStationStaticActivity> readOnlyList = (IReadOnlyList<PlayStationStaticActivity>)ConfigCommon.GetConfig("PlayStationStaticActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PlayStationStaticActivity> list = new List<PlayStationStaticActivity>();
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
			PlayStationStaticActivity rootAsPlayStationStaticActivity = PlayStationStaticActivity.GetRootAsPlayStationStaticActivity(new ByteBuffer(array));
			list.Add(rootAsPlayStationStaticActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PlayStationStaticActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
