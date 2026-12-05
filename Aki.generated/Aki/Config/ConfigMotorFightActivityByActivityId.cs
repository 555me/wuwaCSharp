using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorFightActivityByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorfight.db";

	private const string FILE = "m.摩托战斗_局外.xlsx";

	private const string TABLE = "MotorFightActivity";

	private const string COMMAND = "select BinData from `MotorFightActivity` where ActivityId=?";

	private const string KEY_PREFIX = "MotorFightActivityByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorFightActivityByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorfight.db"),
			("文件", "m.摩托战斗_局外.xlsx"),
			("表名", "MotorFightActivity"),
			("语句", "select BinData from `MotorFightActivity` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorfight.db", "select BinData from `MotorFightActivity` where ActivityId=?");
	}

	public static MotorFightActivity? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorFightActivityByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return MotorFightActivity.GetRootAsMotorFightActivity(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MotorFightActivity rootAsMotorFightActivity = MotorFightActivity.GetRootAsMotorFightActivity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorFightActivityByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorFightActivity;
	}
}
