using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFuncMenuWheelByFuncId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roulette.db";

	private const string FILE = "l.轮盘.xlsx";

	private const string TABLE = "FuncMenuWheel";

	private const string COMMAND = "select BinData from `FuncMenuWheel` where FuncId=?";

	private const string KEY_PREFIX = "FuncMenuWheelByFuncId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFuncMenuWheelByFuncId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roulette.db"),
			("文件", "l.轮盘.xlsx"),
			("表名", "FuncMenuWheel"),
			("语句", "select BinData from `FuncMenuWheel` where FuncId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roulette.db", "select BinData from `FuncMenuWheel` where FuncId=?");
	}

	public static FuncMenuWheel? GetConfig(int p0FuncId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FuncMenuWheelByFuncId"}#{p0FuncId}");
			if (configBuffer != null)
			{
				return FuncMenuWheel.GetRootAsFuncMenuWheel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FuncId", (object)p0FuncId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FuncId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FuncMenuWheel rootAsFuncMenuWheel = FuncMenuWheel.GetRootAsFuncMenuWheel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FuncMenuWheelByFuncId"}#{p0FuncId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFuncMenuWheel;
	}
}
