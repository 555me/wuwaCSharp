using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLevelEntityConfigByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_level_entity.db";

	private const string FILE = "UniverseEditor/Entity/LevelEntity.csv";

	private const string TABLE = "LevelEntityConfig";

	private const string COMMAND = "select BinData from `LevelEntityConfig` where MapId=?";

	private const string KEY_PREFIX = "LevelEntityConfigByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLevelEntityConfigByMapId()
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
			("语句", "select BinData from `LevelEntityConfig` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_level_entity.db", "select BinData from `LevelEntityConfig` where MapId=?");
	}

	public static IReadOnlyList<LevelEntityConfig>? GetConfigList(int p0MapId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LevelEntityConfig> readOnlyList = (IReadOnlyList<LevelEntityConfig>)ConfigCommon.GetConfig($"{"LevelEntityConfigByMapId"}#{p0MapId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair))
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
			ConfigCommon.SaveConfig($"{"LevelEntityConfigByMapId"}#{p0MapId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
