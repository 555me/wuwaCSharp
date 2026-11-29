using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntitySelfEventConfigByKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entityselfeventconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/s.实体自身事件/*.csv*";

	private const string TABLE = "EntitySelfEventConfig";

	private const string COMMAND = "select BinData from `EntitySelfEventConfig` where Key=?";

	private const string KEY_PREFIX = "EntitySelfEventConfigByKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntitySelfEventConfigByKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_entityselfeventconfig.db"),
			("文件", "k.可视化编辑/c.Csv/s.实体自身事件/*.csv*"),
			("表名", "EntitySelfEventConfig"),
			("语句", "select BinData from `EntitySelfEventConfig` where Key=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entityselfeventconfig.db", "select BinData from `EntitySelfEventConfig` where Key=?");
	}

	public static EntitySelfEventConfig? GetConfig(string p0Key, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("EntitySelfEventConfigByKey#" + p0Key);
			if (configBuffer != null)
			{
				return EntitySelfEventConfig.GetRootAsEntitySelfEventConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Key", (object)p0Key));
		if (!ConfigCommon.BindString(HandleId, 1, p0Key, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EntitySelfEventConfig rootAsEntitySelfEventConfig = EntitySelfEventConfig.GetRootAsEntitySelfEventConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("EntitySelfEventConfigByKey#" + p0Key, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEntitySelfEventConfig;
	}
}
