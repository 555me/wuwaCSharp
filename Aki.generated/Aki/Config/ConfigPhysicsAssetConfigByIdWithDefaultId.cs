using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhysicsAssetConfigByIdWithDefaultId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_physics_asset.db";

	private const string FILE = "j.角色物理资产.xlsx";

	private const string TABLE = "PhysicsAssetConfig";

	private const string COMMAND = "select BinData from `PhysicsAssetConfig` where id = ? AND (SELECT count() from `PhysicsAssetConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PhysicsAssetConfig` WHERE id = ?) >0;";

	private const string KEY_PREFIX = "PhysicsAssetConfigByIdWithDefaultId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhysicsAssetConfigByIdWithDefaultId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_physics_asset.db"),
			("文件", "j.角色物理资产.xlsx"),
			("表名", "PhysicsAssetConfig"),
			("语句", "select BinData from `PhysicsAssetConfig` where id = ? AND (SELECT count() from `PhysicsAssetConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PhysicsAssetConfig` WHERE id = ?) >0;")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_physics_asset.db", "select BinData from `PhysicsAssetConfig` where id = ? AND (SELECT count() from `PhysicsAssetConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `PhysicsAssetConfig` WHERE id = ?) >0;");
	}

	public static PhysicsAssetConfig? GetConfig(string p0Id, string p1Id, string p2Id, string p3Id, bool useCache = true)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhysicsAssetConfigByIdWithDefaultId"}#{p0Id}#{p1Id}#{p2Id}#{p3Id}");
			if (configBuffer != null)
			{
				return PhysicsAssetConfig.GetRootAsPhysicsAssetConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p1Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p2Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p3Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 3, p2Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 4, p3Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhysicsAssetConfig rootAsPhysicsAssetConfig = PhysicsAssetConfig.GetRootAsPhysicsAssetConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhysicsAssetConfigByIdWithDefaultId"}#{p0Id}#{p1Id}#{p2Id}#{p3Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhysicsAssetConfig;
	}
}
