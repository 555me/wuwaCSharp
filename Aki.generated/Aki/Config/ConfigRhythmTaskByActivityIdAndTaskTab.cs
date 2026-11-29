using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRhythmTaskByActivityIdAndTaskTab : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rhythmship.db";

	private const string FILE = "j.节奏飞船_局外.xlsx";

	private const string TABLE = "RhythmTask";

	private const string COMMAND = "select BinData from `RhythmTask` where ActivityId=? And TaskTab=?";

	private const string KEY_PREFIX = "RhythmTaskByActivityIdAndTaskTab";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRhythmTaskByActivityIdAndTaskTab()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rhythmship.db"),
			("文件", "j.节奏飞船_局外.xlsx"),
			("表名", "RhythmTask"),
			("语句", "select BinData from `RhythmTask` where ActivityId=? And TaskTab=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rhythmship.db", "select BinData from `RhythmTask` where ActivityId=? And TaskTab=?");
	}

	public static IReadOnlyList<RhythmTask>? GetConfigList(int p0ActivityId, int p1TaskTab, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RhythmTask> readOnlyList = (IReadOnlyList<RhythmTask>)ConfigCommon.GetConfig($"{"RhythmTaskByActivityIdAndTaskTab"}#{p0ActivityId}#{p1TaskTab}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("TaskTab", (object)p1TaskTab));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1TaskTab, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RhythmTask> list = new List<RhythmTask>();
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
			RhythmTask rootAsRhythmTask = RhythmTask.GetRootAsRhythmTask(new ByteBuffer(array));
			list.Add(rootAsRhythmTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RhythmTaskByActivityIdAndTaskTab"}#{p0ActivityId}#{p1TaskTab}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
