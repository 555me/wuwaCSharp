using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrActivityTaskByTaskId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建.xlsx";

	private const string TABLE = "InfrActivityTask";

	private const string COMMAND = "select BinData from `InfrActivityTask` where TaskId=?";

	private const string KEY_PREFIX = "InfrActivityTaskByTaskId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrActivityTaskByTaskId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_infrastructure.db"),
			("文件", "j.基建.xlsx"),
			("表名", "InfrActivityTask"),
			("语句", "select BinData from `InfrActivityTask` where TaskId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrActivityTask` where TaskId=?");
	}

	public static InfrActivityTask? GetConfig(int p0TaskId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"InfrActivityTaskByTaskId"}#{p0TaskId}");
			if (configBuffer != null)
			{
				return InfrActivityTask.GetRootAsInfrActivityTask(configBuffer);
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
		InfrActivityTask rootAsInfrActivityTask = InfrActivityTask.GetRootAsInfrActivityTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"InfrActivityTaskByTaskId"}#{p0TaskId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInfrActivityTask;
	}
}
