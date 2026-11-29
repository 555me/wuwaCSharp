using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntitySkillPreloadByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entity_skill_preload.db";

	private const string FILE = "Preload/EntitySkillPreload.csv";

	private const string TABLE = "EntitySkillPreload";

	private const string COMMAND = "select BinData from `EntitySkillPreload`";

	private const string KEY_PREFIX = "EntitySkillPreloadByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntitySkillPreloadByAll()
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
			("语句", "select BinData from `EntitySkillPreload`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entity_skill_preload.db", "select BinData from `EntitySkillPreload`");
	}

	public static IReadOnlyList<EntitySkillPreload>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EntitySkillPreload> readOnlyList = (IReadOnlyList<EntitySkillPreload>)ConfigCommon.GetConfig("EntitySkillPreloadByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EntitySkillPreload> list = new List<EntitySkillPreload>();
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
			EntitySkillPreload rootAsEntitySkillPreload = EntitySkillPreload.GetRootAsEntitySkillPreload(new ByteBuffer(array));
			list.Add(rootAsEntitySkillPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EntitySkillPreloadByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
