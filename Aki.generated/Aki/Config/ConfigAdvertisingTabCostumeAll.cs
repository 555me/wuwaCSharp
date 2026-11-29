using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdvertisingTabCostumeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advertisingpage.db";

	private const string FILE = "x.下一版本核心内容展示.xlsx";

	private const string TABLE = "AdvertisingTabCostume";

	private const string COMMAND = "select BinData from `AdvertisingTabCostume`";

	private const string KEY_PREFIX = "AdvertisingTabCostumeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdvertisingTabCostumeAll()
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
			("表名", "AdvertisingTabCostume"),
			("语句", "select BinData from `AdvertisingTabCostume`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advertisingpage.db", "select BinData from `AdvertisingTabCostume`");
	}

	public static IReadOnlyList<AdvertisingTabCostume>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdvertisingTabCostume> readOnlyList = (IReadOnlyList<AdvertisingTabCostume>)ConfigCommon.GetConfig("AdvertisingTabCostumeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdvertisingTabCostume> list = new List<AdvertisingTabCostume>();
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
			AdvertisingTabCostume rootAsAdvertisingTabCostume = AdvertisingTabCostume.GetRootAsAdvertisingTabCostume(new ByteBuffer(array));
			list.Add(rootAsAdvertisingTabCostume);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdvertisingTabCostumeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
