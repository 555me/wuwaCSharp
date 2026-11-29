using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomVicePolishConfigByPropCount : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomVicePolishConfig";

	private const string COMMAND = "select BinData from `PhantomVicePolishConfig` where PropCount=?";

	private const string KEY_PREFIX = "PhantomVicePolishConfigByPropCount";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomVicePolishConfigByPropCount()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantom.db"),
			("文件", "h.幻象.xlsx"),
			("表名", "PhantomVicePolishConfig"),
			("语句", "select BinData from `PhantomVicePolishConfig` where PropCount=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomVicePolishConfig` where PropCount=?");
	}

	public static PhantomVicePolishConfig? GetConfig(int p0PropCount, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhantomVicePolishConfigByPropCount"}#{p0PropCount}");
			if (configBuffer != null)
			{
				return PhantomVicePolishConfig.GetRootAsPhantomVicePolishConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PropCount", (object)p0PropCount));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PropCount, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhantomVicePolishConfig rootAsPhantomVicePolishConfig = PhantomVicePolishConfig.GetRootAsPhantomVicePolishConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhantomVicePolishConfigByPropCount"}#{p0PropCount}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhantomVicePolishConfig;
	}
}
