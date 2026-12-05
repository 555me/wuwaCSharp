using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeekCardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weekcard.db";

	private const string FILE = "z.周卡.xlsx";

	private const string TABLE = "WeekCard";

	private const string COMMAND = "select BinData from `WeekCard`";

	private const string KEY_PREFIX = "WeekCardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeekCardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weekcard.db"),
			("文件", "z.周卡.xlsx"),
			("表名", "WeekCard"),
			("语句", "select BinData from `WeekCard`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weekcard.db", "select BinData from `WeekCard`");
	}

	public static IReadOnlyList<WeekCard>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WeekCard> readOnlyList = (IReadOnlyList<WeekCard>)ConfigCommon.GetConfig("WeekCardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WeekCard> list = new List<WeekCard>();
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
			WeekCard rootAsWeekCard = WeekCard.GetRootAsWeekCard(new ByteBuffer(array));
			list.Add(rootAsWeekCard);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WeekCardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
