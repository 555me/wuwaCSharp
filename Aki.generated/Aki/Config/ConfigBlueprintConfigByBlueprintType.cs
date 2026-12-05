using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBlueprintConfigByBlueprintType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_blueprint.db";

	private const string FILE = "UniverseEditor/Entity/Blueprint.csv";

	private const string TABLE = "BlueprintConfig";

	private const string COMMAND = "select BinData from `BlueprintConfig` where BlueprintType=?";

	private const string KEY_PREFIX = "BlueprintConfigByBlueprintType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBlueprintConfigByBlueprintType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_blueprint.db"),
			("文件", "UniverseEditor/Entity/Blueprint.csv"),
			("表名", "BlueprintConfig"),
			("语句", "select BinData from `BlueprintConfig` where BlueprintType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_blueprint.db", "select BinData from `BlueprintConfig` where BlueprintType=?");
	}

	public static BlueprintConfig? GetConfig(string p0BlueprintType, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("BlueprintConfigByBlueprintType#" + p0BlueprintType);
			if (configBuffer != null)
			{
				return BlueprintConfig.GetRootAsBlueprintConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BlueprintType", (object)p0BlueprintType));
		if (!ConfigCommon.BindString(HandleId, 1, p0BlueprintType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BlueprintConfig rootAsBlueprintConfig = BlueprintConfig.GetRootAsBlueprintConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("BlueprintConfigByBlueprintType#" + p0BlueprintType, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBlueprintConfig;
	}
}
