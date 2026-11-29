using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewbieCarnivalTaskByTaskType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newbiecarnival.db";

	private const string FILE = "x.新手嘉年华.xlsx";

	private const string TABLE = "NewbieCarnivalTask";

	private const string COMMAND = "select BinData from `NewbieCarnivalTask` where TaskType=?";

	private const string KEY_PREFIX = "NewbieCarnivalTaskByTaskType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewbieCarnivalTaskByTaskType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newbiecarnival.db"),
			("文件", "x.新手嘉年华.xlsx"),
			("表名", "NewbieCarnivalTask"),
			("语句", "select BinData from `NewbieCarnivalTask` where TaskType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newbiecarnival.db", "select BinData from `NewbieCarnivalTask` where TaskType=?");
	}

	public static IReadOnlyList<NewbieCarnivalTask>? GetConfigList(int p0TaskType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewbieCarnivalTask> readOnlyList = (IReadOnlyList<NewbieCarnivalTask>)ConfigCommon.GetConfig($"{"NewbieCarnivalTaskByTaskType"}#{p0TaskType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TaskType", (object)p0TaskType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TaskType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NewbieCarnivalTask> list = new List<NewbieCarnivalTask>();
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
			NewbieCarnivalTask rootAsNewbieCarnivalTask = NewbieCarnivalTask.GetRootAsNewbieCarnivalTask(new ByteBuffer(array));
			list.Add(rootAsNewbieCarnivalTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NewbieCarnivalTaskByTaskType"}#{p0TaskType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
