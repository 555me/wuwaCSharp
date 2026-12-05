using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigItemExchangeLimitByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_item_exchange.db";

	private const string FILE = "d.道具兑换.xlsx";

	private const string TABLE = "ItemExchangeLimit";

	private const string COMMAND = "select BinData from `ItemExchangeLimit` where ItemId=?";

	private const string KEY_PREFIX = "ItemExchangeLimitByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigItemExchangeLimitByItemId()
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
			("表名", "ItemExchangeLimit"),
			("语句", "select BinData from `ItemExchangeLimit` where ItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_item_exchange.db", "select BinData from `ItemExchangeLimit` where ItemId=?");
	}

	public static ItemExchangeLimit? GetConfig(int p0ItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ItemExchangeLimitByItemId"}#{p0ItemId}");
			if (configBuffer != null)
			{
				return ItemExchangeLimit.GetRootAsItemExchangeLimit(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemId", (object)p0ItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		ItemExchangeLimit rootAsItemExchangeLimit = ItemExchangeLimit.GetRootAsItemExchangeLimit(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ItemExchangeLimitByItemId"}#{p0ItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsItemExchangeLimit;
	}
}
