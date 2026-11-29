using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBulletPreloadByActorBlueprint : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bullet_preload.db";

	private const string FILE = "Preload/BulletPreload.csv";

	private const string TABLE = "BulletPreload";

	private const string COMMAND = "select BinData from `BulletPreload` where ActorBlueprint=?";

	private const string KEY_PREFIX = "BulletPreloadByActorBlueprint";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBulletPreloadByActorBlueprint()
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
			("语句", "select BinData from `BulletPreload` where ActorBlueprint=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bullet_preload.db", "select BinData from `BulletPreload` where ActorBlueprint=?");
	}

	public static IReadOnlyList<BulletPreload>? GetConfigList(string p0ActorBlueprint, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BulletPreload> readOnlyList = (IReadOnlyList<BulletPreload>)ConfigCommon.GetConfig("BulletPreloadByActorBlueprint#" + p0ActorBlueprint);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActorBlueprint", (object)p0ActorBlueprint));
		if (!ConfigCommon.BindString(HandleId, 1, p0ActorBlueprint, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BulletPreload> list = new List<BulletPreload>();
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
			BulletPreload rootAsBulletPreload = BulletPreload.GetRootAsBulletPreload(new ByteBuffer(array));
			list.Add(rootAsBulletPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BulletPreloadByActorBlueprint#" + p0ActorBlueprint, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
