using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayShopTabByShopIdAndTabId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_payshop.db";

	private const string FILE = "s.商业化商城.xlsx";

	private const string TABLE = "PayShopTab";

	private const string COMMAND = "select BinData from `PayShopTab` where ShopId=? And TabId=?";

	private const string KEY_PREFIX = "PayShopTabByShopIdAndTabId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayShopTabByShopIdAndTabId()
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
			("表名", "PayShopTab"),
			("语句", "select BinData from `PayShopTab` where ShopId=? And TabId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_payshop.db", "select BinData from `PayShopTab` where ShopId=? And TabId=?");
	}

	public static PayShopTab? GetConfig(int p0ShopId, int p1TabId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PayShopTabByShopIdAndTabId"}#{p0ShopId}#{p1TabId}");
			if (configBuffer != null)
			{
				return PayShopTab.GetRootAsPayShopTab(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShopId", (object)p0ShopId));
		((List<(string, object)>)(object)LogPair).Add(("TabId", (object)p1TabId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShopId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1TabId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PayShopTab rootAsPayShopTab = PayShopTab.GetRootAsPayShopTab(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PayShopTabByShopIdAndTabId"}#{p0ShopId}#{p1TabId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPayShopTab;
	}
}
