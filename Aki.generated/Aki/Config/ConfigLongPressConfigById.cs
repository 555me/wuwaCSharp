using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLongPressConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_longpress_config.db";

	private const string FILE = "c.长按组件配置.xlsx";

	private const string TABLE = "LongPressConfig";

	private const string COMMAND = "select BinData from `LongPressConfig` where Id = ?";

	private const string KEY_PREFIX = "LongPressConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLongPressConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_longpress_config.db"),
			("文件", "c.长按组件配置.xlsx"),
			("表名", "LongPressConfig"),
			("语句", "select BinData from `LongPressConfig` where Id = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_longpress_config.db", "select BinData from `LongPressConfig` where Id = ?");
	}

	public static LongPressConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LongPressConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return LongPressConfig.GetRootAsLongPressConfig(configBuffer);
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
		LongPressConfig rootAsLongPressConfig = LongPressConfig.GetRootAsLongPressConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LongPressConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLongPressConfig;
	}
}
