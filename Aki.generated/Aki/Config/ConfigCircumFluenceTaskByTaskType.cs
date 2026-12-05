using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCircumFluenceTaskByTaskType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_circumfluence.db";

	private const string FILE = "h.回流活动.xlsx";

	private const string TABLE = "CircumFluenceTask";

	private const string COMMAND = "select BinData from `CircumFluenceTask` where TaskType=?";

	private const string KEY_PREFIX = "CircumFluenceTaskByTaskType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCircumFluenceTaskByTaskType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_circumfluence.db"),
			("文件", "h.回流活动.xlsx"),
			("表名", "CircumFluenceTask"),
			("语句", "select BinData from `CircumFluenceTask` where TaskType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_circumfluence.db", "select BinData from `CircumFluenceTask` where TaskType=?");
	}

	public static IReadOnlyList<CircumFluenceTask>? GetConfigList(int p0TaskType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CircumFluenceTask> readOnlyList = (IReadOnlyList<CircumFluenceTask>)ConfigCommon.GetConfig($"{"CircumFluenceTaskByTaskType"}#{p0TaskType}");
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
		List<CircumFluenceTask> list = new List<CircumFluenceTask>();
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
			CircumFluenceTask rootAsCircumFluenceTask = CircumFluenceTask.GetRootAsCircumFluenceTask(new ByteBuffer(array));
			list.Add(rootAsCircumFluenceTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CircumFluenceTaskByTaskType"}#{p0TaskType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
