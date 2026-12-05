using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAreaReportByAreaIdAndStage : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_area.db";

	private const string FILE = "q.区域.xlsx";

	private const string TABLE = "AreaReport";

	private const string COMMAND = "select BinData from `AreaReport` where AreaId=? AND Stage=?";

	private const string KEY_PREFIX = "AreaReportByAreaIdAndStage";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAreaReportByAreaIdAndStage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_area.db"),
			("文件", "q.区域.xlsx"),
			("表名", "AreaReport"),
			("语句", "select BinData from `AreaReport` where AreaId=? AND Stage=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_area.db", "select BinData from `AreaReport` where AreaId=? AND Stage=?");
	}

	public static AreaReport? GetConfig(int p0AreaId, int p1Stage, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AreaReportByAreaIdAndStage"}#{p0AreaId}#{p1Stage}");
			if (configBuffer != null)
			{
				return AreaReport.GetRootAsAreaReport(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AreaId", (object)p0AreaId));
		((List<(string, object)>)(object)LogPair).Add(("Stage", (object)p1Stage));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AreaId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Stage, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AreaReport rootAsAreaReport = AreaReport.GetRootAsAreaReport(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AreaReportByAreaIdAndStage"}#{p0AreaId}#{p1Stage}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAreaReport;
	}
}
