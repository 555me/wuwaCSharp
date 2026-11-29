using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillBySkillGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skill.db";

	private const string FILE = "j.技能.xlsx";

	private const string TABLE = "Skill";

	private const string COMMAND = "select BinData from `Skill` where SkillGroupId = ?";

	private const string KEY_PREFIX = "SkillBySkillGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillBySkillGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_skill.db"),
			("文件", "j.技能.xlsx"),
			("表名", "Skill"),
			("语句", "select BinData from `Skill` where SkillGroupId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skill.db", "select BinData from `Skill` where SkillGroupId = ?");
	}

	public static IReadOnlyList<Skill>? GetConfigList(int p0SkillGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Skill> readOnlyList = (IReadOnlyList<Skill>)ConfigCommon.GetConfig($"{"SkillBySkillGroupId"}#{p0SkillGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkillGroupId", (object)p0SkillGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkillGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Skill> list = new List<Skill>();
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
			Skill rootAsSkill = Skill.GetRootAsSkill(new ByteBuffer(array));
			list.Add(rootAsSkill);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillBySkillGroupId"}#{p0SkillGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
