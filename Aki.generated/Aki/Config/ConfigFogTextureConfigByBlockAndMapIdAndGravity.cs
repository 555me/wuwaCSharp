using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFogTextureConfigByBlockAndMapIdAndGravity : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mapfog.db";

	private const string FILE = "d.地图迷雾.xlsx";

	private const string TABLE = "FogTextureConfig";

	private const string COMMAND = "select BinData from `FogTextureConfig` where Block=? And MapId=? And GravityFlip=?";

	private const string KEY_PREFIX = "FogTextureConfigByBlockAndMapIdAndGravity";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFogTextureConfigByBlockAndMapIdAndGravity()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mapfog.db"),
			("文件", "d.地图迷雾.xlsx"),
			("表名", "FogTextureConfig"),
			("语句", "select BinData from `FogTextureConfig` where Block=? And MapId=? And GravityFlip=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mapfog.db", "select BinData from `FogTextureConfig` where Block=? And MapId=? And GravityFlip=?");
	}

	public static FogTextureConfig? GetConfig(string p0Block, int p1MapId, int p2GravityFlip, bool useCache = true)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FogTextureConfigByBlockAndMapIdAndGravity"}#{p0Block}#{p1MapId}#{p2GravityFlip}");
			if (configBuffer != null)
			{
				return FogTextureConfig.GetRootAsFogTextureConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Block", (object)p0Block));
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p1MapId));
		((List<(string, object)>)(object)LogPair).Add(("GravityFlip", (object)p2GravityFlip));
		if (!ConfigCommon.BindString(HandleId, 1, p0Block, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1MapId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2GravityFlip, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FogTextureConfig rootAsFogTextureConfig = FogTextureConfig.GetRootAsFogTextureConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FogTextureConfigByBlockAndMapIdAndGravity"}#{p0Block}#{p1MapId}#{p2GravityFlip}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFogTextureConfig;
	}
}
