using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuickHackSkillById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_quickhack.db";

	private const string FILE = "k.快速破解.xlsx";

	private const string TABLE = "QuickHackSkill";

	private const string COMMAND = "select BinData from `QuickHackSkill` where Id = ?";

	private const string KEY_PREFIX = "QuickHackSkillById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuickHackSkillById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_quickhack.db"),
			("文件", "k.快速破解.xlsx"),
			("表名", "QuickHackSkill"),
			("语句", "select BinData from `QuickHackSkill` where Id = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_quickhack.db", "select BinData from `QuickHackSkill` where Id = ?");
	}

	public static QuickHackSkill? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuickHackSkillById"}#{p0Id}");
			if (configBuffer != null)
			{
				return QuickHackSkill.GetRootAsQuickHackSkill(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		QuickHackSkill rootAsQuickHackSkill = QuickHackSkill.GetRootAsQuickHackSkill(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuickHackSkillById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuickHackSkill;
	}
}
