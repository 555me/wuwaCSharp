using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorDevelopTaskByTaskId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motordeveloptask.db";

	private const string FILE = "m.摩托养成活动.xlsx";

	private const string TABLE = "MotorDevelopTask";

	private const string COMMAND = "select BinData from `MotorDevelopTask` where TaskId=?";

	private const string KEY_PREFIX = "MotorDevelopTaskByTaskId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorDevelopTaskByTaskId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motordeveloptask.db"),
			("文件", "m.摩托养成活动.xlsx"),
			("表名", "MotorDevelopTask"),
			("语句", "select BinData from `MotorDevelopTask` where TaskId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motordeveloptask.db", "select BinData from `MotorDevelopTask` where TaskId=?");
	}

	public static MotorDevelopTask? GetConfig(int p0TaskId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorDevelopTaskByTaskId"}#{p0TaskId}");
			if (configBuffer != null)
			{
				return MotorDevelopTask.GetRootAsMotorDevelopTask(configBuffer);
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
		MotorDevelopTask rootAsMotorDevelopTask = MotorDevelopTask.GetRootAsMotorDevelopTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorDevelopTaskByTaskId"}#{p0TaskId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorDevelopTask;
	}
}
