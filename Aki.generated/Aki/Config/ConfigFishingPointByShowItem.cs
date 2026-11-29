using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFishingPointByShowItem : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fishing.db";

	private const string FILE = "b.捕鱼相关.xlsx";

	private const string TABLE = "FishingPoint";

	private const string COMMAND = "select BinData from `FishingPoint` where ShowItem=?";

	private const string KEY_PREFIX = "FishingPointByShowItem";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFishingPointByShowItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fishing.db"),
			("文件", "b.捕鱼相关.xlsx"),
			("表名", "FishingPoint"),
			("语句", "select BinData from `FishingPoint` where ShowItem=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fishing.db", "select BinData from `FishingPoint` where ShowItem=?");
	}

	public static IReadOnlyList<FishingPoint>? GetConfigList(int p0ShowItem, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FishingPoint> readOnlyList = (IReadOnlyList<FishingPoint>)ConfigCommon.GetConfig($"{"FishingPointByShowItem"}#{p0ShowItem}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShowItem", (object)p0ShowItem));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShowItem, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FishingPoint> list = new List<FishingPoint>();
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
			FishingPoint rootAsFishingPoint = FishingPoint.GetRootAsFishingPoint(new ByteBuffer(array));
			list.Add(rootAsFishingPoint);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FishingPointByShowItem"}#{p0ShowItem}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
