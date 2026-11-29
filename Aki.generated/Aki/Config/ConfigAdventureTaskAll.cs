using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdventureTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_adventuretask.db";

	private const string FILE = "k.开拓任务.xlsx";

	private const string TABLE = "AdventureTask";

	private const string COMMAND = "select BinData from `AdventureTask`";

	private const string KEY_PREFIX = "AdventureTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdventureTaskAll()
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
			("表名", "AdventureTask"),
			("语句", "select BinData from `AdventureTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_adventuretask.db", "select BinData from `AdventureTask`");
	}

	public static IReadOnlyList<AdventureTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdventureTask> readOnlyList = (IReadOnlyList<AdventureTask>)ConfigCommon.GetConfig("AdventureTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdventureTask> list = new List<AdventureTask>();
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
			AdventureTask rootAsAdventureTask = AdventureTask.GetRootAsAdventureTask(new ByteBuffer(array));
			list.Add(rootAsAdventureTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdventureTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
