using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryPluginBoxItemByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语道具.xlsx";

	private const string TABLE = "HonamiStoryPluginBoxItem";

	private const string COMMAND = "select BinData from `HonamiStoryPluginBoxItem` where ActivityId=?";

	private const string KEY_PREFIX = "HonamiStoryPluginBoxItemByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryPluginBoxItemByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语道具.xlsx"),
			("表名", "HonamiStoryPluginBoxItem"),
			("语句", "select BinData from `HonamiStoryPluginBoxItem` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryPluginBoxItem` where ActivityId=?");
	}

	public static IReadOnlyList<HonamiStoryPluginBoxItem>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryPluginBoxItem> readOnlyList = (IReadOnlyList<HonamiStoryPluginBoxItem>)ConfigCommon.GetConfig($"{"HonamiStoryPluginBoxItemByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<HonamiStoryPluginBoxItem> list = new List<HonamiStoryPluginBoxItem>();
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
			HonamiStoryPluginBoxItem rootAsHonamiStoryPluginBoxItem = HonamiStoryPluginBoxItem.GetRootAsHonamiStoryPluginBoxItem(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryPluginBoxItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HonamiStoryPluginBoxItemByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
