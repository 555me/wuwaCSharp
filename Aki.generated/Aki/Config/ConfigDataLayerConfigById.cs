using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDataLayerConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_datalayer.db";

	private const string FILE = "k.可视化编辑/c.Csv/d.DataLayer/*.csv*";

	private const string TABLE = "DataLayerConfig";

	private const string COMMAND = "select BinData from `DataLayerConfig` where Id=?";

	private const string KEY_PREFIX = "DataLayerConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDataLayerConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_datalayer.db"),
			("文件", "k.可视化编辑/c.Csv/d.DataLayer/*.csv*"),
			("表名", "DataLayerConfig"),
			("语句", "select BinData from `DataLayerConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_datalayer.db", "select BinData from `DataLayerConfig` where Id=?");
	}

	public static DataLayerConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DataLayerConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return DataLayerConfig.GetRootAsDataLayerConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DataLayerConfig rootAsDataLayerConfig = DataLayerConfig.GetRootAsDataLayerConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DataLayerConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDataLayerConfig;
	}
}
