using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFishingShipSkinAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fishing.db";

	private const string FILE = "b.捕鱼船坞.xlsx";

	private const string TABLE = "FishingShipSkin";

	private const string COMMAND = "select BinData from `FishingShipSkin`";

	private const string KEY_PREFIX = "FishingShipSkinAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFishingShipSkinAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fishing.db"),
			("文件", "b.捕鱼船坞.xlsx"),
			("表名", "FishingShipSkin"),
			("语句", "select BinData from `FishingShipSkin`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fishing.db", "select BinData from `FishingShipSkin`");
	}

	public static IReadOnlyList<FishingShipSkin>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FishingShipSkin> readOnlyList = (IReadOnlyList<FishingShipSkin>)ConfigCommon.GetConfig("FishingShipSkinAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FishingShipSkin> list = new List<FishingShipSkin>();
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
			FishingShipSkin rootAsFishingShipSkin = FishingShipSkin.GetRootAsFishingShipSkin(new ByteBuffer(array));
			list.Add(rootAsFishingShipSkin);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FishingShipSkinAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
