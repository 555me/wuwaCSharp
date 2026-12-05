using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFunctionConditionByFunctionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_function.db";

	private const string FILE = "g.功能开启.xlsx";

	private const string TABLE = "FunctionCondition";

	private const string COMMAND = "select BinData from `FunctionCondition` where FunctionId=?";

	private const string KEY_PREFIX = "FunctionConditionByFunctionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFunctionConditionByFunctionId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_function.db"),
			("文件", "g.功能开启.xlsx"),
			("表名", "FunctionCondition"),
			("语句", "select BinData from `FunctionCondition` where FunctionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_function.db", "select BinData from `FunctionCondition` where FunctionId=?");
	}

	public static FunctionCondition? GetConfig(int p0FunctionId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FunctionConditionByFunctionId"}#{p0FunctionId}");
			if (configBuffer != null)
			{
				return FunctionCondition.GetRootAsFunctionCondition(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FunctionId", (object)p0FunctionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FunctionId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FunctionCondition rootAsFunctionCondition = FunctionCondition.GetRootAsFunctionCondition(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FunctionConditionByFunctionId"}#{p0FunctionId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFunctionCondition;
	}
}
