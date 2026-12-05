using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLifePointActivityByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_lifepoint.db";

	private const string FILE = "y.溢彩画.xlsx";

	private const string TABLE = "LifePointActivity";

	private const string COMMAND = "select BinData from `LifePointActivity` where ActivityId=?";

	private const string KEY_PREFIX = "LifePointActivityByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLifePointActivityByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_lifepoint.db"),
			("文件", "y.溢彩画.xlsx"),
			("表名", "LifePointActivity"),
			("语句", "select BinData from `LifePointActivity` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_lifepoint.db", "select BinData from `LifePointActivity` where ActivityId=?");
	}

	public static LifePointActivity? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LifePointActivityByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return LifePointActivity.GetRootAsLifePointActivity(configBuffer);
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
		LifePointActivity rootAsLifePointActivity = LifePointActivity.GetRootAsLifePointActivity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LifePointActivityByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLifePointActivity;
	}
}
