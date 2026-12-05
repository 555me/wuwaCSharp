using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLevelEntityConfigByBlueprintType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_level_entity.db";

	private const string FILE = "UniverseEditor/Entity/LevelEntity.csv";

	private const string TABLE = "LevelEntityConfig";

	private const string COMMAND = "select BinData from `LevelEntityConfig` where BlueprintType=?";

	private const string KEY_PREFIX = "LevelEntityConfigByBlueprintType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLevelEntityConfigByBlueprintType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_level_entity.db"),
			("文件", "UniverseEditor/Entity/LevelEntity.csv"),
			("表名", "LevelEntityConfig"),
			("语句", "select BinData from `LevelEntityConfig` where BlueprintType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_level_entity.db", "select BinData from `LevelEntityConfig` where BlueprintType=?");
	}

	public static IReadOnlyList<LevelEntityConfig>? GetConfigList(string p0BlueprintType, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LevelEntityConfig> readOnlyList = (IReadOnlyList<LevelEntityConfig>)ConfigCommon.GetConfig("LevelEntityConfigByBlueprintType#" + p0BlueprintType);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BlueprintType", (object)p0BlueprintType));
		if (!ConfigCommon.BindString(HandleId, 1, p0BlueprintType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<LevelEntityConfig> list = new List<LevelEntityConfig>();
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
			LevelEntityConfig rootAsLevelEntityConfig = LevelEntityConfig.GetRootAsLevelEntityConfig(new ByteBuffer(array));
			list.Add(rootAsLevelEntityConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LevelEntityConfigByBlueprintType#" + p0BlueprintType, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
