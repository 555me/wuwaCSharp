using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntityGravityConfigByMapIdAndEntityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entitygravity.db";

	private const string FILE = "UniverseEditor/Gravity/重力方向_Json_GravityAbnormalEntityList.csv";

	private const string TABLE = "EntityGravityConfig";

	private const string COMMAND = "select BinData from `EntityGravityConfig` where MapId=? And EntityId=?";

	private const string KEY_PREFIX = "EntityGravityConfigByMapIdAndEntityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntityGravityConfigByMapIdAndEntityId()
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
			("语句", "select BinData from `EntityGravityConfig` where MapId=? And EntityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entitygravity.db", "select BinData from `EntityGravityConfig` where MapId=? And EntityId=?");
	}

	public static EntityGravityConfig? GetConfig(int p0MapId, int p1EntityId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EntityGravityConfigByMapIdAndEntityId"}#{p0MapId}#{p1EntityId}");
			if (configBuffer != null)
			{
				return EntityGravityConfig.GetRootAsEntityGravityConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		((List<(string, object)>)(object)LogPair).Add(("EntityId", (object)p1EntityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1EntityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EntityGravityConfig rootAsEntityGravityConfig = EntityGravityConfig.GetRootAsEntityGravityConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EntityGravityConfigByMapIdAndEntityId"}#{p0MapId}#{p1EntityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEntityGravityConfig;
	}
}
