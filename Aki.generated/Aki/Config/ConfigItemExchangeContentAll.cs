using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigItemExchangeContentAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_item_exchange.db";

	private const string FILE = "d.道具兑换.xlsx";

	private const string TABLE = "ItemExchangeContent";

	private const string COMMAND = "select BinData from `ItemExchangeContent`";

	private const string KEY_PREFIX = "ItemExchangeContentAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigItemExchangeContentAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_item_exchange.db"),
			("文件", "d.道具兑换.xlsx"),
			("表名", "ItemExchangeContent"),
			("语句", "select BinData from `ItemExchangeContent`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_item_exchange.db", "select BinData from `ItemExchangeContent`");
	}

	public static IReadOnlyList<ItemExchangeContent>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ItemExchangeContent> readOnlyList = (IReadOnlyList<ItemExchangeContent>)ConfigCommon.GetConfig("ItemExchangeContentAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ItemExchangeContent> list = new List<ItemExchangeContent>();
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
			ItemExchangeContent rootAsItemExchangeContent = ItemExchangeContent.GetRootAsItemExchangeContent(new ByteBuffer(array));
			list.Add(rootAsItemExchangeContent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ItemExchangeContentAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
