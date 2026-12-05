using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigToughCalcRatioById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tough_modifier.db";

	private const string FILE = "r.韧性计算系数.xlsx";

	private const string TABLE = "ToughCalcRatio";

	private const string COMMAND = "select BinData from `ToughCalcRatio` where Id=?";

	private const string KEY_PREFIX = "ToughCalcRatioById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigToughCalcRatioById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tough_modifier.db"),
			("文件", "r.韧性计算系数.xlsx"),
			("表名", "ToughCalcRatio"),
			("语句", "select BinData from `ToughCalcRatio` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tough_modifier.db", "select BinData from `ToughCalcRatio` where Id=?");
	}

	public static ToughCalcRatio? GetConfig(long p0Id, bool useCache = true)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ToughCalcRatioById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ToughCalcRatio.GetRootAsToughCalcRatio(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindFloat64(HandleId, 1, (double)p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ToughCalcRatio rootAsToughCalcRatio = ToughCalcRatio.GetRootAsToughCalcRatio(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ToughCalcRatioById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsToughCalcRatio;
	}
}
