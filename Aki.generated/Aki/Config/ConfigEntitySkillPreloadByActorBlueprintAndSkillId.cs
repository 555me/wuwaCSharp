using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntitySkillPreloadByActorBlueprintAndSkillId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entity_skill_preload.db";

	private const string FILE = "Preload/EntitySkillPreload.csv";

	private const string TABLE = "EntitySkillPreload";

	private const string COMMAND = "select BinData from `EntitySkillPreload` where ActorBlueprint=? AND SkillId=?";

	private const string KEY_PREFIX = "EntitySkillPreloadByActorBlueprintAndSkillId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntitySkillPreloadByActorBlueprintAndSkillId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_entity_skill_preload.db"),
			("文件", "Preload/EntitySkillPreload.csv"),
			("表名", "EntitySkillPreload"),
			("语句", "select BinData from `EntitySkillPreload` where ActorBlueprint=? AND SkillId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entity_skill_preload.db", "select BinData from `EntitySkillPreload` where ActorBlueprint=? AND SkillId=?");
	}

	public static EntitySkillPreload? GetConfig(string p0ActorBlueprint, int p1SkillId, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EntitySkillPreloadByActorBlueprintAndSkillId"}#{p0ActorBlueprint}#{p1SkillId}");
			if (configBuffer != null)
			{
				return EntitySkillPreload.GetRootAsEntitySkillPreload(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActorBlueprint", (object)p0ActorBlueprint));
		((List<(string, object)>)(object)LogPair).Add(("SkillId", (object)p1SkillId));
		if (!ConfigCommon.BindString(HandleId, 1, p0ActorBlueprint, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1SkillId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EntitySkillPreload rootAsEntitySkillPreload = EntitySkillPreload.GetRootAsEntitySkillPreload(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EntitySkillPreloadByActorBlueprintAndSkillId"}#{p0ActorBlueprint}#{p1SkillId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEntitySkillPreload;
	}
}
