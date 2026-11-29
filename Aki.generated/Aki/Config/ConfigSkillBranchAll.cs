using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillBranchAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skill.db";

	private const string FILE = "j.技能.xlsx";

	private const string TABLE = "SkillBranch";

	private const string COMMAND = "select BinData from `SkillBranch`";

	private const string KEY_PREFIX = "SkillBranchAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillBranchAll()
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
			("表名", "SkillBranch"),
			("语句", "select BinData from `SkillBranch`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skill.db", "select BinData from `SkillBranch`");
	}

	public static IReadOnlyList<SkillBranch>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillBranch> readOnlyList = (IReadOnlyList<SkillBranch>)ConfigCommon.GetConfig("SkillBranchAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SkillBranch> list = new List<SkillBranch>();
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
			SkillBranch rootAsSkillBranch = SkillBranch.GetRootAsSkillBranch(new ByteBuffer(array));
			list.Add(rootAsSkillBranch);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SkillBranchAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
