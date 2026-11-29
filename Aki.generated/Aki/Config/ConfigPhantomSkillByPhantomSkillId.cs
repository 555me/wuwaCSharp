using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomSkillByPhantomSkillId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomSkill";

	private const string COMMAND = "select BinData from `PhantomSkill` where PhantomSkillId=?";

	private const string KEY_PREFIX = "PhantomSkillByPhantomSkillId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomSkillByPhantomSkillId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantom.db"),
			("文件", "h.幻象.xlsx"),
			("表名", "PhantomSkill"),
			("语句", "select BinData from `PhantomSkill` where PhantomSkillId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomSkill` where PhantomSkillId=?");
	}

	public static IReadOnlyList<PhantomSkill>? GetConfigList(int p0PhantomSkillId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomSkill> readOnlyList = (IReadOnlyList<PhantomSkill>)ConfigCommon.GetConfig($"{"PhantomSkillByPhantomSkillId"}#{p0PhantomSkillId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PhantomSkillId", (object)p0PhantomSkillId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PhantomSkillId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhantomSkill> list = new List<PhantomSkill>();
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
			PhantomSkill rootAsPhantomSkill = PhantomSkill.GetRootAsPhantomSkill(new ByteBuffer(array));
			list.Add(rootAsPhantomSkill);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhantomSkillByPhantomSkillId"}#{p0PhantomSkillId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
