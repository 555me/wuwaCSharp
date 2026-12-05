using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLevelPlayInfoMappingConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_levelplayinfomappingconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/w.玩法信息映射/*.csv*";

	private const string TABLE = "LevelPlayInfoMappingConfig";

	private const string COMMAND = "select BinData from `LevelPlayInfoMappingConfig`";

	private const string KEY_PREFIX = "LevelPlayInfoMappingConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLevelPlayInfoMappingConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_levelplayinfomappingconfig.db"),
			("文件", "k.可视化编辑/c.Csv/w.玩法信息映射/*.csv*"),
			("表名", "LevelPlayInfoMappingConfig"),
			("语句", "select BinData from `LevelPlayInfoMappingConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_levelplayinfomappingconfig.db", "select BinData from `LevelPlayInfoMappingConfig`");
	}

	public static IReadOnlyList<LevelPlayInfoMappingConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LevelPlayInfoMappingConfig> readOnlyList = (IReadOnlyList<LevelPlayInfoMappingConfig>)ConfigCommon.GetConfig("LevelPlayInfoMappingConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LevelPlayInfoMappingConfig> list = new List<LevelPlayInfoMappingConfig>();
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
			LevelPlayInfoMappingConfig rootAsLevelPlayInfoMappingConfig = LevelPlayInfoMappingConfig.GetRootAsLevelPlayInfoMappingConfig(new ByteBuffer(array));
			list.Add(rootAsLevelPlayInfoMappingConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LevelPlayInfoMappingConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
