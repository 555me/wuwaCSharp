using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillLevelBySkillLevelGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skill.db";

	private const string FILE = "j.技能.xlsx";

	private const string TABLE = "SkillLevel";

	private const string COMMAND = "select BinData from `SkillLevel` where SkillLevelGroupId = ?";

	private const string KEY_PREFIX = "SkillLevelBySkillLevelGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillLevelBySkillLevelGroupId()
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
			("表名", "SkillLevel"),
			("语句", "select BinData from `SkillLevel` where SkillLevelGroupId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skill.db", "select BinData from `SkillLevel` where SkillLevelGroupId = ?");
	}

	public static IReadOnlyList<SkillLevel>? GetConfigList(int p0SkillLevelGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillLevel> readOnlyList = (IReadOnlyList<SkillLevel>)ConfigCommon.GetConfig($"{"SkillLevelBySkillLevelGroupId"}#{p0SkillLevelGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkillLevelGroupId", (object)p0SkillLevelGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkillLevelGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillLevel> list = new List<SkillLevel>();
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
			SkillLevel rootAsSkillLevel = SkillLevel.GetRootAsSkillLevel(new ByteBuffer(array));
			list.Add(rootAsSkillLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillLevelBySkillLevelGroupId"}#{p0SkillLevelGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
