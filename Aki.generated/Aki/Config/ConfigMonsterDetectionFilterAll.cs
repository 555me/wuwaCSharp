using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterDetectionFilterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_adventure_detect.db";

	private const string FILE = "k.开拓探测.xlsx";

	private const string TABLE = "MonsterDetectionFilter";

	private const string COMMAND = "select BinData from `MonsterDetectionFilter`";

	private const string KEY_PREFIX = "MonsterDetectionFilterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterDetectionFilterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_adventure_detect.db"),
			("文件", "k.开拓探测.xlsx"),
			("表名", "MonsterDetectionFilter"),
			("语句", "select BinData from `MonsterDetectionFilter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_adventure_detect.db", "select BinData from `MonsterDetectionFilter`");
	}

	public static IReadOnlyList<MonsterDetectionFilter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MonsterDetectionFilter> readOnlyList = (IReadOnlyList<MonsterDetectionFilter>)ConfigCommon.GetConfig("MonsterDetectionFilterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MonsterDetectionFilter> list = new List<MonsterDetectionFilter>();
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
			MonsterDetectionFilter rootAsMonsterDetectionFilter = MonsterDetectionFilter.GetRootAsMonsterDetectionFilter(new ByteBuffer(array));
			list.Add(rootAsMonsterDetectionFilter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MonsterDetectionFilterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
