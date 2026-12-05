using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBlueprintConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_blueprint.db";

	private const string FILE = "UniverseEditor/Entity/Blueprint.csv";

	private const string TABLE = "BlueprintConfig";

	private const string COMMAND = "select BinData from `BlueprintConfig`";

	private const string KEY_PREFIX = "BlueprintConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBlueprintConfigAll()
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
			("语句", "select BinData from `BlueprintConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_blueprint.db", "select BinData from `BlueprintConfig`");
	}

	public static IReadOnlyList<BlueprintConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BlueprintConfig> readOnlyList = (IReadOnlyList<BlueprintConfig>)ConfigCommon.GetConfig("BlueprintConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BlueprintConfig> list = new List<BlueprintConfig>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			BlueprintConfig rootAsBlueprintConfig = BlueprintConfig.GetRootAsBlueprintConfig(new ByteBuffer(array));
			list.Add(rootAsBlueprintConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BlueprintConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
