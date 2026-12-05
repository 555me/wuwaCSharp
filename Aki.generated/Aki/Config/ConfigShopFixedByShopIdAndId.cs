using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigShopFixedByShopIdAndId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shop.db";

	private const string FILE = "s.商城.xlsx";

	private const string TABLE = "ShopFixed";

	private const string COMMAND = "select BinData from `ShopFixed` where ShopId =? AND Id = ?";

	private const string KEY_PREFIX = "ShopFixedByShopIdAndId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigShopFixedByShopIdAndId()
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
			("语句", "select BinData from `ShopFixed` where ShopId =? AND Id = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shop.db", "select BinData from `ShopFixed` where ShopId =? AND Id = ?");
	}

	public static ShopFixed? GetConfig(int p0ShopId, int p1Id, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ShopFixedByShopIdAndId"}#{p0ShopId}#{p1Id}");
			if (configBuffer != null)
			{
				return ShopFixed.GetRootAsShopFixed(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShopId", (object)p0ShopId));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p1Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShopId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ShopFixed rootAsShopFixed = ShopFixed.GetRootAsShopFixed(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ShopFixedByShopIdAndId"}#{p0ShopId}#{p1Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsShopFixed;
	}
}
