using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayShopDirectGoodsByGoodsId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_payshop.db";

	private const string FILE = "s.商业化商城.xlsx";

	private const string TABLE = "PayShopDirectGoods";

	private const string COMMAND = "select BinData from `PayShopDirectGoods` where GoodsId=?";

	private const string KEY_PREFIX = "PayShopDirectGoodsByGoodsId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayShopDirectGoodsByGoodsId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_payshop.db"),
			("文件", "s.商业化商城.xlsx"),
			("表名", "PayShopDirectGoods"),
			("语句", "select BinData from `PayShopDirectGoods` where GoodsId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_payshop.db", "select BinData from `PayShopDirectGoods` where GoodsId=?");
	}

	public static PayShopDirectGoods? GetConfig(int p0GoodsId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PayShopDirectGoodsByGoodsId"}#{p0GoodsId}");
			if (configBuffer != null)
			{
				return PayShopDirectGoods.GetRootAsPayShopDirectGoods(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GoodsId", (object)p0GoodsId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GoodsId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PayShopDirectGoods rootAsPayShopDirectGoods = PayShopDirectGoods.GetRootAsPayShopDirectGoods(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PayShopDirectGoodsByGoodsId"}#{p0GoodsId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPayShopDirectGoods;
	}
}
