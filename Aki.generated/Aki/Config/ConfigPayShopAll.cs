using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayShopAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_payshop.db";

	private const string FILE = "s.商业化商城.xlsx";

	private const string TABLE = "PayShop";

	private const string COMMAND = "select BinData from `PayShop`";

	private const string KEY_PREFIX = "PayShopAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayShopAll()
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
			("表名", "PayShop"),
			("语句", "select BinData from `PayShop`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_payshop.db", "select BinData from `PayShop`");
	}

	public static IReadOnlyList<PayShop>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PayShop> readOnlyList = (IReadOnlyList<PayShop>)ConfigCommon.GetConfig("PayShopAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PayShop> list = new List<PayShop>();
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
			PayShop rootAsPayShop = PayShop.GetRootAsPayShop(new ByteBuffer(array));
			list.Add(rootAsPayShop);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PayShopAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
