using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGlobalConfigFromCsvByName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_global_config.db";

	private const string FILE = "k.可视化编辑/c.Csv/q.全局配置/*.csv*";

	private const string TABLE = "GlobalConfigFromCsv";

	private const string COMMAND = "select BinData from `GlobalConfigFromCsv` where Name=?";

	private const string KEY_PREFIX = "GlobalConfigFromCsvByName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGlobalConfigFromCsvByName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_global_config.db"),
			("文件", "k.可视化编辑/c.Csv/q.全局配置/*.csv*"),
			("表名", "GlobalConfigFromCsv"),
			("语句", "select BinData from `GlobalConfigFromCsv` where Name=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_global_config.db", "select BinData from `GlobalConfigFromCsv` where Name=?");
	}

	public static GlobalConfigFromCsv? GetConfig(string p0Name, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GlobalConfigFromCsvByName#" + p0Name);
			if (configBuffer != null)
			{
				return GlobalConfigFromCsv.GetRootAsGlobalConfigFromCsv(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Name", (object)p0Name));
		if (!ConfigCommon.BindString(HandleId, 1, p0Name, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GlobalConfigFromCsv rootAsGlobalConfigFromCsv = GlobalConfigFromCsv.GetRootAsGlobalConfigFromCsv(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GlobalConfigFromCsvByName#" + p0Name, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGlobalConfigFromCsv;
	}
}
