using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssSettleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabyss.db";

	private const string FILE = "s.深渊爬塔副本.xlsx";

	private const string TABLE = "AbyssSettle";

	private const string COMMAND = "select BinData from `AbyssSettle`";

	private const string KEY_PREFIX = "AbyssSettleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssSettleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabyss.db"),
			("文件", "s.深渊爬塔副本.xlsx"),
			("表名", "AbyssSettle"),
			("语句", "select BinData from `AbyssSettle`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabyss.db", "select BinData from `AbyssSettle`");
	}

	public static IReadOnlyList<AbyssSettle>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssSettle> readOnlyList = (IReadOnlyList<AbyssSettle>)ConfigCommon.GetConfig("AbyssSettleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AbyssSettle> list = new List<AbyssSettle>();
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
			AbyssSettle rootAsAbyssSettle = AbyssSettle.GetRootAsAbyssSettle(new ByteBuffer(array));
			list.Add(rootAsAbyssSettle);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbyssSettleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
