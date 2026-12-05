using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigShopFixedByShopId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shop.db";

	private const string FILE = "s.商城.xlsx";

	private const string TABLE = "ShopFixed";

	private const string COMMAND = "select BinData from `ShopFixed` where ShopId = ?";

	private const string KEY_PREFIX = "ShopFixedByShopId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigShopFixedByShopId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_shop.db"),
			("文件", "s.商城.xlsx"),
			("表名", "ShopFixed"),
			("语句", "select BinData from `ShopFixed` where ShopId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shop.db", "select BinData from `ShopFixed` where ShopId = ?");
	}

	public static IReadOnlyList<ShopFixed>? GetConfigList(int p0ShopId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ShopFixed> readOnlyList = (IReadOnlyList<ShopFixed>)ConfigCommon.GetConfig($"{"ShopFixedByShopId"}#{p0ShopId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShopId", (object)p0ShopId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShopId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ShopFixed> list = new List<ShopFixed>();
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
			ShopFixed rootAsShopFixed = ShopFixed.GetRootAsShopFixed(new ByteBuffer(array));
			list.Add(rootAsShopFixed);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ShopFixedByShopId"}#{p0ShopId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
