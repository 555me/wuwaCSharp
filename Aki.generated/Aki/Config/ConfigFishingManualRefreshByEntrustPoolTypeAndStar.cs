using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFishingManualRefreshByEntrustPoolTypeAndStar : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fishing.db";

	private const string FILE = "b.捕鱼委托.xlsx";

	private const string TABLE = "FishingManualRefresh";

	private const string COMMAND = "select BinData from `FishingManualRefresh` where EntrustPoolType=? And Star=?";

	private const string KEY_PREFIX = "FishingManualRefreshByEntrustPoolTypeAndStar";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFishingManualRefreshByEntrustPoolTypeAndStar()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fishing.db"),
			("文件", "b.捕鱼委托.xlsx"),
			("表名", "FishingManualRefresh"),
			("语句", "select BinData from `FishingManualRefresh` where EntrustPoolType=? And Star=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fishing.db", "select BinData from `FishingManualRefresh` where EntrustPoolType=? And Star=?");
	}

	public static IReadOnlyList<FishingManualRefresh>? GetConfigList(int p0EntrustPoolType, int p1Star, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FishingManualRefresh> readOnlyList = (IReadOnlyList<FishingManualRefresh>)ConfigCommon.GetConfig($"{"FishingManualRefreshByEntrustPoolTypeAndStar"}#{p0EntrustPoolType}#{p1Star}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EntrustPoolType", (object)p0EntrustPoolType));
		((List<(string, object)>)(object)LogPair).Add(("Star", (object)p1Star));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EntrustPoolType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Star, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FishingManualRefresh> list = new List<FishingManualRefresh>();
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
			FishingManualRefresh rootAsFishingManualRefresh = FishingManualRefresh.GetRootAsFishingManualRefresh(new ByteBuffer(array));
			list.Add(rootAsFishingManualRefresh);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FishingManualRefreshByEntrustPoolTypeAndStar"}#{p0EntrustPoolType}#{p1Star}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
