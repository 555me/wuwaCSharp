using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPerformanceLimitByViewName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uiextrabehavior.db";

	private const string FILE = "u.Ui额外行为.xlsx";

	private const string TABLE = "PerformanceLimit";

	private const string COMMAND = "select BinData from `PerformanceLimit` where ViewName=?";

	private const string KEY_PREFIX = "PerformanceLimitByViewName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPerformanceLimitByViewName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_uiextrabehavior.db"),
			("文件", "u.Ui额外行为.xlsx"),
			("表名", "PerformanceLimit"),
			("语句", "select BinData from `PerformanceLimit` where ViewName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uiextrabehavior.db", "select BinData from `PerformanceLimit` where ViewName=?");
	}

	public static PerformanceLimit? GetConfig(string p0ViewName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("PerformanceLimitByViewName#" + p0ViewName);
			if (configBuffer != null)
			{
				return PerformanceLimit.GetRootAsPerformanceLimit(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ViewName", (object)p0ViewName));
		if (!ConfigCommon.BindString(HandleId, 1, p0ViewName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PerformanceLimit rootAsPerformanceLimit = PerformanceLimit.GetRootAsPerformanceLimit(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("PerformanceLimitByViewName#" + p0ViewName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPerformanceLimit;
	}
}
