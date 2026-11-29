using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeeklyFrameAwardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklychallenge.db";

	private const string FILE = "z.周常框架.xlsx";

	private const string TABLE = "WeeklyFrameAward";

	private const string COMMAND = "select BinData from `WeeklyFrameAward`";

	private const string KEY_PREFIX = "WeeklyFrameAwardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeeklyFrameAwardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weeklychallenge.db"),
			("文件", "z.周常框架.xlsx"),
			("表名", "WeeklyFrameAward"),
			("语句", "select BinData from `WeeklyFrameAward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklychallenge.db", "select BinData from `WeeklyFrameAward`");
	}

	public static IReadOnlyList<WeeklyFrameAward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WeeklyFrameAward> readOnlyList = (IReadOnlyList<WeeklyFrameAward>)ConfigCommon.GetConfig("WeeklyFrameAwardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WeeklyFrameAward> list = new List<WeeklyFrameAward>();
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
			WeeklyFrameAward rootAsWeeklyFrameAward = WeeklyFrameAward.GetRootAsWeeklyFrameAward(new ByteBuffer(array));
			list.Add(rootAsWeeklyFrameAward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WeeklyFrameAwardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
