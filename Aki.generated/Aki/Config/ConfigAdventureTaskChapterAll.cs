using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdventureTaskChapterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_adventuretask.db";

	private const string FILE = "k.开拓任务.xlsx";

	private const string TABLE = "AdventureTaskChapter";

	private const string COMMAND = "select BinData from `AdventureTaskChapter`";

	private const string KEY_PREFIX = "AdventureTaskChapterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdventureTaskChapterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_adventuretask.db"),
			("文件", "k.开拓任务.xlsx"),
			("表名", "AdventureTaskChapter"),
			("语句", "select BinData from `AdventureTaskChapter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_adventuretask.db", "select BinData from `AdventureTaskChapter`");
	}

	public static IReadOnlyList<AdventureTaskChapter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdventureTaskChapter> readOnlyList = (IReadOnlyList<AdventureTaskChapter>)ConfigCommon.GetConfig("AdventureTaskChapterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdventureTaskChapter> list = new List<AdventureTaskChapter>();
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
			AdventureTaskChapter rootAsAdventureTaskChapter = AdventureTaskChapter.GetRootAsAdventureTaskChapter(new ByteBuffer(array));
			list.Add(rootAsAdventureTaskChapter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdventureTaskChapterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
