using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKujiAwardsGroupByKujiId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwukuji.db";

	private const string FILE = "w.呜呜一番赏.xlsx";

	private const string TABLE = "KujiAwardsGroup";

	private const string COMMAND = "select BinData from `KujiAwardsGroup` where KujiId=?";

	private const string KEY_PREFIX = "KujiAwardsGroupByKujiId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKujiAwardsGroupByKujiId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wuwukuji.db"),
			("文件", "w.呜呜一番赏.xlsx"),
			("表名", "KujiAwardsGroup"),
			("语句", "select BinData from `KujiAwardsGroup` where KujiId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwukuji.db", "select BinData from `KujiAwardsGroup` where KujiId=?");
	}

	public static IReadOnlyList<KujiAwardsGroup>? GetConfigList(int p0KujiId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KujiAwardsGroup> readOnlyList = (IReadOnlyList<KujiAwardsGroup>)ConfigCommon.GetConfig($"{"KujiAwardsGroupByKujiId"}#{p0KujiId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("KujiId", (object)p0KujiId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0KujiId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<KujiAwardsGroup> list = new List<KujiAwardsGroup>();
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
			KujiAwardsGroup rootAsKujiAwardsGroup = KujiAwardsGroup.GetRootAsKujiAwardsGroup(new ByteBuffer(array));
			list.Add(rootAsKujiAwardsGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"KujiAwardsGroupByKujiId"}#{p0KujiId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
