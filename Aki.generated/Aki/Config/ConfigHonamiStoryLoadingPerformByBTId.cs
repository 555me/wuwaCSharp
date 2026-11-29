using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryLoadingPerformByBTId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局外.xlsx";

	private const string TABLE = "HonamiStoryLoadingPerform";

	private const string COMMAND = "select BinData from `HonamiStoryLoadingPerform` where MainBTId=?";

	private const string KEY_PREFIX = "HonamiStoryLoadingPerformByBTId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryLoadingPerformByBTId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语局外.xlsx"),
			("表名", "HonamiStoryLoadingPerform"),
			("语句", "select BinData from `HonamiStoryLoadingPerform` where MainBTId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryLoadingPerform` where MainBTId=?");
	}

	public static IReadOnlyList<HonamiStoryLoadingPerform>? GetConfigList(int p0MainBTId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryLoadingPerform> readOnlyList = (IReadOnlyList<HonamiStoryLoadingPerform>)ConfigCommon.GetConfig($"{"HonamiStoryLoadingPerformByBTId"}#{p0MainBTId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MainBTId", (object)p0MainBTId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MainBTId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<HonamiStoryLoadingPerform> list = new List<HonamiStoryLoadingPerform>();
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
			HonamiStoryLoadingPerform rootAsHonamiStoryLoadingPerform = HonamiStoryLoadingPerform.GetRootAsHonamiStoryLoadingPerform(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryLoadingPerform);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HonamiStoryLoadingPerformByBTId"}#{p0MainBTId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
