using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigArchipelagoTaskByTaskId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_archipelago.db";

	private const string FILE = "q.千岛路书4.0.xlsx";

	private const string TABLE = "ArchipelagoTask";

	private const string COMMAND = "select BinData from `ArchipelagoTask` where TaskId=?";

	private const string KEY_PREFIX = "ArchipelagoTaskByTaskId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigArchipelagoTaskByTaskId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_archipelago.db"),
			("文件", "q.千岛路书4.0.xlsx"),
			("表名", "ArchipelagoTask"),
			("语句", "select BinData from `ArchipelagoTask` where TaskId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_archipelago.db", "select BinData from `ArchipelagoTask` where TaskId=?");
	}

	public static ArchipelagoTask? GetConfig(int p0TaskId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ArchipelagoTaskByTaskId"}#{p0TaskId}");
			if (configBuffer != null)
			{
				return ArchipelagoTask.GetRootAsArchipelagoTask(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TaskId", (object)p0TaskId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TaskId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		ArchipelagoTask rootAsArchipelagoTask = ArchipelagoTask.GetRootAsArchipelagoTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ArchipelagoTaskByTaskId"}#{p0TaskId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsArchipelagoTask;
	}
}
