using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBulletPreloadByActorBlueprintAndBulletId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bullet_preload.db";

	private const string FILE = "Preload/BulletPreload.csv";

	private const string TABLE = "BulletPreload";

	private const string COMMAND = "select BinData from `BulletPreload` where ActorBlueprint=? AND BulletId=?";

	private const string KEY_PREFIX = "BulletPreloadByActorBlueprintAndBulletId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBulletPreloadByActorBlueprintAndBulletId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_bullet_preload.db"),
			("文件", "Preload/BulletPreload.csv"),
			("表名", "BulletPreload"),
			("语句", "select BinData from `BulletPreload` where ActorBlueprint=? AND BulletId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bullet_preload.db", "select BinData from `BulletPreload` where ActorBlueprint=? AND BulletId=?");
	}

	public static BulletPreload? GetConfig(string p0ActorBlueprint, long p1BulletId, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BulletPreloadByActorBlueprintAndBulletId"}#{p0ActorBlueprint}#{p1BulletId}");
			if (configBuffer != null)
			{
				return BulletPreload.GetRootAsBulletPreload(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActorBlueprint", (object)p0ActorBlueprint));
		((List<(string, object)>)(object)LogPair).Add(("BulletId", (object)p1BulletId));
		if (!ConfigCommon.BindString(HandleId, 1, p0ActorBlueprint, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindBigInt(HandleId, 2, p1BulletId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BulletPreload rootAsBulletPreload = BulletPreload.GetRootAsBulletPreload(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BulletPreloadByActorBlueprintAndBulletId"}#{p0ActorBlueprint}#{p1BulletId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBulletPreload;
	}
}
