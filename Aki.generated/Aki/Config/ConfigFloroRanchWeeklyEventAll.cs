using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchWeeklyEventAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanchevent.db";

	private const string FILE = "f.弗洛洛牧场_事件.xlsx";

	private const string TABLE = "FloroRanchWeeklyEvent";

	private const string COMMAND = "select BinData from `FloroRanchWeeklyEvent`";

	private const string KEY_PREFIX = "FloroRanchWeeklyEventAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchWeeklyEventAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanchevent.db"),
			("文件", "f.弗洛洛牧场_事件.xlsx"),
			("表名", "FloroRanchWeeklyEvent"),
			("语句", "select BinData from `FloroRanchWeeklyEvent`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanchevent.db", "select BinData from `FloroRanchWeeklyEvent`");
	}

	public static IReadOnlyList<FloroRanchWeeklyEvent>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchWeeklyEvent> readOnlyList = (IReadOnlyList<FloroRanchWeeklyEvent>)ConfigCommon.GetConfig("FloroRanchWeeklyEventAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchWeeklyEvent> list = new List<FloroRanchWeeklyEvent>();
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
			FloroRanchWeeklyEvent rootAsFloroRanchWeeklyEvent = FloroRanchWeeklyEvent.GetRootAsFloroRanchWeeklyEvent(new ByteBuffer(array));
			list.Add(rootAsFloroRanchWeeklyEvent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchWeeklyEventAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
