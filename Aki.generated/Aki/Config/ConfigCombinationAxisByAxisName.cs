using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCombinationAxisByAxisName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "CombinationAxis";

	private const string COMMAND = "select BinData from `CombinationAxis` where AxisName=?";

	private const string KEY_PREFIX = "CombinationAxisByAxisName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCombinationAxisByAxisName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_input_settings.db"),
			("文件", "s.输入配置.xlsx"),
			("表名", "CombinationAxis"),
			("语句", "select BinData from `CombinationAxis` where AxisName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `CombinationAxis` where AxisName=?");
	}

	public static CombinationAxis? GetConfig(string p0AxisName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("CombinationAxisByAxisName#" + p0AxisName);
			if (configBuffer != null)
			{
				return CombinationAxis.GetRootAsCombinationAxis(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AxisName", (object)p0AxisName));
		if (!ConfigCommon.BindString(HandleId, 1, p0AxisName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CombinationAxis rootAsCombinationAxis = CombinationAxis.GetRootAsCombinationAxis(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("CombinationAxisByAxisName#" + p0AxisName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCombinationAxis;
	}
}
