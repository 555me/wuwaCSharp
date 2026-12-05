using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKujiQuestAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwukuji.db";

	private const string FILE = "w.呜呜一番赏.xlsx";

	private const string TABLE = "KujiQuest";

	private const string COMMAND = "select BinData from `KujiQuest`";

	private const string KEY_PREFIX = "KujiQuestAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKujiQuestAll()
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
			("表名", "KujiQuest"),
			("语句", "select BinData from `KujiQuest`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwukuji.db", "select BinData from `KujiQuest`");
	}

	public static IReadOnlyList<KujiQuest>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KujiQuest> readOnlyList = (IReadOnlyList<KujiQuest>)ConfigCommon.GetConfig("KujiQuestAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KujiQuest> list = new List<KujiQuest>();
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
			KujiQuest rootAsKujiQuest = KujiQuest.GetRootAsKujiQuest(new ByteBuffer(array));
			list.Add(rootAsKujiQuest);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KujiQuestAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
