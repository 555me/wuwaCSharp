using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigConsumptiveTaskById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_consumptiveactivity.db";

	private const string FILE = "l.累消活动.xlsx";

	private const string TABLE = "ConsumptiveTask";

	private const string COMMAND = "select BinData from `ConsumptiveTask` where Id=?";

	private const string KEY_PREFIX = "ConsumptiveTaskById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigConsumptiveTaskById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_consumptiveactivity.db"),
			("文件", "l.累消活动.xlsx"),
			("表名", "ConsumptiveTask"),
			("语句", "select BinData from `ConsumptiveTask` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_consumptiveactivity.db", "select BinData from `ConsumptiveTask` where Id=?");
	}

	public static ConsumptiveTask? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ConsumptiveTaskById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ConsumptiveTask.GetRootAsConsumptiveTask(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ConsumptiveTask rootAsConsumptiveTask = ConsumptiveTask.GetRootAsConsumptiveTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ConsumptiveTaskById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsConsumptiveTask;
	}
}
