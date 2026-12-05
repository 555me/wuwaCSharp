using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKujiAwardsGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwukuji.db";

	private const string FILE = "w.呜呜一番赏.xlsx";

	private const string TABLE = "KujiAwardsGroup";

	private const string COMMAND = "select BinData from `KujiAwardsGroup`";

	private const string KEY_PREFIX = "KujiAwardsGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKujiAwardsGroupAll()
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
			("语句", "select BinData from `KujiAwardsGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwukuji.db", "select BinData from `KujiAwardsGroup`");
	}

	public static IReadOnlyList<KujiAwardsGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KujiAwardsGroup> readOnlyList = (IReadOnlyList<KujiAwardsGroup>)ConfigCommon.GetConfig("KujiAwardsGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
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
			ConfigCommon.SaveConfig("KujiAwardsGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
