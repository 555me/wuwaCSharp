using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTemplateConfigByBlueprintType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_template.db";

	private const string FILE = "UniverseEditor/Entity/Template.csv";

	private const string TABLE = "TemplateConfig";

	private const string COMMAND = "select BinData from `TemplateConfig` where BlueprintType=?";

	private const string KEY_PREFIX = "TemplateConfigByBlueprintType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTemplateConfigByBlueprintType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_template.db"),
			("文件", "UniverseEditor/Entity/Template.csv"),
			("表名", "TemplateConfig"),
			("语句", "select BinData from `TemplateConfig` where BlueprintType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_template.db", "select BinData from `TemplateConfig` where BlueprintType=?");
	}

	public static TemplateConfig? GetConfig(string p0BlueprintType, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("TemplateConfigByBlueprintType#" + p0BlueprintType);
			if (configBuffer != null)
			{
				return TemplateConfig.GetRootAsTemplateConfig(configBuffer);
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
		TemplateConfig rootAsTemplateConfig = TemplateConfig.GetRootAsTemplateConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("TemplateConfigByBlueprintType#" + p0BlueprintType, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTemplateConfig;
	}
}
