using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayShopRecommendAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_payshop.db";

	private const string FILE = "s.商业化商城.xlsx";

	private const string TABLE = "PayShopRecommend";

	private const string COMMAND = "select BinData from `PayShopRecommend`";

	private const string KEY_PREFIX = "PayShopRecommendAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayShopRecommendAll()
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
			("表名", "PayShopRecommend"),
			("语句", "select BinData from `PayShopRecommend`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_payshop.db", "select BinData from `PayShopRecommend`");
	}

	public static IReadOnlyList<PayShopRecommend>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PayShopRecommend> readOnlyList = (IReadOnlyList<PayShopRecommend>)ConfigCommon.GetConfig("PayShopRecommendAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PayShopRecommend> list = new List<PayShopRecommend>();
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
			PayShopRecommend rootAsPayShopRecommend = PayShopRecommend.GetRootAsPayShopRecommend(new ByteBuffer(array));
			list.Add(rootAsPayShopRecommend);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PayShopRecommendAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
