using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabysssuit.db";

	private const string FILE = "s.深渊爬塔.xlsx";

	private const string TABLE = "AbyssItem";

	private const string COMMAND = "select BinData from `AbyssItem`";

	private const string KEY_PREFIX = "AbyssItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssItemAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabysssuit.db"),
			("文件", "s.深渊爬塔.xlsx"),
			("表名", "AbyssItem"),
			("语句", "select BinData from `AbyssItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabysssuit.db", "select BinData from `AbyssItem`");
	}

	public static IReadOnlyList<AbyssItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssItem> readOnlyList = (IReadOnlyList<AbyssItem>)ConfigCommon.GetConfig("AbyssItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AbyssItem> list = new List<AbyssItem>();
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
			AbyssItem rootAsAbyssItem = AbyssItem.GetRootAsAbyssItem(new ByteBuffer(array));
			list.Add(rootAsAbyssItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbyssItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
