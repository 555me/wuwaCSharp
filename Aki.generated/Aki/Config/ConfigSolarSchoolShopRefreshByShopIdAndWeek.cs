using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolShopRefreshByShopIdAndWeek : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_投放.xlsx";

	private const string TABLE = "SolarSchoolShopRefresh";

	private const string COMMAND = "select BinData from `SolarSchoolShopRefresh` where ShopId=? AND Week=?";

	private const string KEY_PREFIX = "SolarSchoolShopRefreshByShopIdAndWeek";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolShopRefreshByShopIdAndWeek()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_投放.xlsx"),
			("表名", "SolarSchoolShopRefresh"),
			("语句", "select BinData from `SolarSchoolShopRefresh` where ShopId=? AND Week=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolShopRefresh` where ShopId=? AND Week=?");
	}

	public static SolarSchoolShopRefresh? GetConfig(int p0ShopId, int p1Week, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SolarSchoolShopRefreshByShopIdAndWeek"}#{p0ShopId}#{p1Week}");
			if (configBuffer != null)
			{
				return SolarSchoolShopRefresh.GetRootAsSolarSchoolShopRefresh(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShopId", (object)p0ShopId));
		((List<(string, object)>)(object)LogPair).Add(("Week", (object)p1Week));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShopId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Week, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SolarSchoolShopRefresh rootAsSolarSchoolShopRefresh = SolarSchoolShopRefresh.GetRootAsSolarSchoolShopRefresh(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SolarSchoolShopRefreshByShopIdAndWeek"}#{p0ShopId}#{p1Week}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSolarSchoolShopRefresh;
	}
}
