using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntityGravityConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entitygravity.db";

	private const string FILE = "UniverseEditor/Gravity/重力方向_Json_GravityAbnormalEntityList.csv";

	private const string TABLE = "EntityGravityConfig";

	private const string COMMAND = "select BinData from `EntityGravityConfig`";

	private const string KEY_PREFIX = "EntityGravityConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntityGravityConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_entitygravity.db"),
			("文件", "UniverseEditor/Gravity/重力方向_Json_GravityAbnormalEntityList.csv"),
			("表名", "EntityGravityConfig"),
			("语句", "select BinData from `EntityGravityConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entitygravity.db", "select BinData from `EntityGravityConfig`");
	}

	public static IReadOnlyList<EntityGravityConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EntityGravityConfig> readOnlyList = (IReadOnlyList<EntityGravityConfig>)ConfigCommon.GetConfig("EntityGravityConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EntityGravityConfig> list = new List<EntityGravityConfig>();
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
			EntityGravityConfig rootAsEntityGravityConfig = EntityGravityConfig.GetRootAsEntityGravityConfig(new ByteBuffer(array));
			list.Add(rootAsEntityGravityConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EntityGravityConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
