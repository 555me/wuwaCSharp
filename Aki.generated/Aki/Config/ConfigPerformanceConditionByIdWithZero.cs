using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPerformanceConditionByIdWithZero : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roleidle.db";

	private const string FILE = "d.待机动作播放条件.xlsx";

	private const string TABLE = "PerformanceCondition";

	private const string COMMAND = "select BinData from `PerformanceCondition` where id=0 AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) >0;";

	private const string KEY_PREFIX = "PerformanceConditionByIdWithZero";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPerformanceConditionByIdWithZero()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roleidle.db"),
			("文件", "d.待机动作播放条件.xlsx"),
			("表名", "PerformanceCondition"),
			("语句", "select BinData from `PerformanceCondition` where id=0 AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) >0;")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roleidle.db", "select BinData from `PerformanceCondition` where id=0 AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PerformanceCondition` WHERE id = ?) >0;");
	}

	public static PerformanceCondition? GetConfig(int p0Id, int p1Id, int p2Id, bool useCache = true)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PerformanceConditionByIdWithZero"}#{p0Id}#{p1Id}#{p2Id}");
			if (configBuffer != null)
			{
				return PerformanceCondition.GetRootAsPerformanceCondition(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p1Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p2Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PerformanceCondition rootAsPerformanceCondition = PerformanceCondition.GetRootAsPerformanceCondition(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PerformanceConditionByIdWithZero"}#{p0Id}#{p1Id}#{p2Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPerformanceCondition;
	}
}
