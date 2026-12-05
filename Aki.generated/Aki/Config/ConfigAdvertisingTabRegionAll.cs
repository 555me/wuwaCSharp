using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdvertisingTabRegionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advertisingpage.db";

	private const string FILE = "x.下一版本核心内容展示.xlsx";

	private const string TABLE = "AdvertisingTabRegion";

	private const string COMMAND = "select BinData from `AdvertisingTabRegion`";

	private const string KEY_PREFIX = "AdvertisingTabRegionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdvertisingTabRegionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_advertisingpage.db"),
			("文件", "x.下一版本核心内容展示.xlsx"),
			("表名", "AdvertisingTabRegion"),
			("语句", "select BinData from `AdvertisingTabRegion`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advertisingpage.db", "select BinData from `AdvertisingTabRegion`");
	}

	public static IReadOnlyList<AdvertisingTabRegion>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdvertisingTabRegion> readOnlyList = (IReadOnlyList<AdvertisingTabRegion>)ConfigCommon.GetConfig("AdvertisingTabRegionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdvertisingTabRegion> list = new List<AdvertisingTabRegion>();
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
			AdvertisingTabRegion rootAsAdvertisingTabRegion = AdvertisingTabRegion.GetRootAsAdvertisingTabRegion(new ByteBuffer(array));
			list.Add(rootAsAdvertisingTabRegion);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdvertisingTabRegionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
