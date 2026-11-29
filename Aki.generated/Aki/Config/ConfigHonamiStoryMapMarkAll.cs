using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryMapMarkAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局内.xlsx";

	private const string TABLE = "HonamiStoryMapMark";

	private const string COMMAND = "select BinData from `HonamiStoryMapMark`";

	private const string KEY_PREFIX = "HonamiStoryMapMarkAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryMapMarkAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语局内.xlsx"),
			("表名", "HonamiStoryMapMark"),
			("语句", "select BinData from `HonamiStoryMapMark`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryMapMark`");
	}

	public static IReadOnlyList<HonamiStoryMapMark>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryMapMark> readOnlyList = (IReadOnlyList<HonamiStoryMapMark>)ConfigCommon.GetConfig("HonamiStoryMapMarkAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<HonamiStoryMapMark> list = new List<HonamiStoryMapMark>();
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
			HonamiStoryMapMark rootAsHonamiStoryMapMark = HonamiStoryMapMark.GetRootAsHonamiStoryMapMark(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryMapMark);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("HonamiStoryMapMarkAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
