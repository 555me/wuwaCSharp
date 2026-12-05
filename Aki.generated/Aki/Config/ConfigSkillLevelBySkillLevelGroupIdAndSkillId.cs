using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillLevelBySkillLevelGroupIdAndSkillId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skill.db";

	private const string FILE = "j.技能.xlsx";

	private const string TABLE = "SkillLevel";

	private const string COMMAND = "select BinData from `SkillLevel` where SkillLevelGroupId = ? AND SkillId = ?";

	private const string KEY_PREFIX = "SkillLevelBySkillLevelGroupIdAndSkillId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillLevelBySkillLevelGroupIdAndSkillId()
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
			("语句", "select BinData from `SkillLevel` where SkillLevelGroupId = ? AND SkillId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skill.db", "select BinData from `SkillLevel` where SkillLevelGroupId = ? AND SkillId = ?");
	}

	public static SkillLevel? GetConfig(int p0SkillLevelGroupId, int p1SkillId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SkillLevelBySkillLevelGroupIdAndSkillId"}#{p0SkillLevelGroupId}#{p1SkillId}");
			if (configBuffer != null)
			{
				return SkillLevel.GetRootAsSkillLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkillLevelGroupId", (object)p0SkillLevelGroupId));
		((List<(string, object)>)(object)LogPair).Add(("SkillId", (object)p1SkillId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkillLevelGroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1SkillId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SkillLevel rootAsSkillLevel = SkillLevel.GetRootAsSkillLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SkillLevelBySkillLevelGroupIdAndSkillId"}#{p0SkillLevelGroupId}#{p1SkillId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSkillLevel;
	}
}
