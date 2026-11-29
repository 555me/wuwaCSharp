using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlagChallengeRoleLevelByActivityIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flagchallenge.db";

	private const string FILE = "c.插旗活动局内.xlsx";

	private const string TABLE = "FlagChallengeRoleLevel";

	private const string COMMAND = "select BinData from `FlagChallengeRoleLevel` where ActivityId=? AND Level=?";

	private const string KEY_PREFIX = "FlagChallengeRoleLevelByActivityIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlagChallengeRoleLevelByActivityIdAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flagchallenge.db"),
			("文件", "c.插旗活动局内.xlsx"),
			("表名", "FlagChallengeRoleLevel"),
			("语句", "select BinData from `FlagChallengeRoleLevel` where ActivityId=? AND Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flagchallenge.db", "select BinData from `FlagChallengeRoleLevel` where ActivityId=? AND Level=?");
	}

	public static FlagChallengeRoleLevel? GetConfig(int p0ActivityId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FlagChallengeRoleLevelByActivityIdAndLevel"}#{p0ActivityId}#{p1Level}");
			if (configBuffer != null)
			{
				return FlagChallengeRoleLevel.GetRootAsFlagChallengeRoleLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FlagChallengeRoleLevel rootAsFlagChallengeRoleLevel = FlagChallengeRoleLevel.GetRootAsFlagChallengeRoleLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FlagChallengeRoleLevelByActivityIdAndLevel"}#{p0ActivityId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFlagChallengeRoleLevel;
	}
}
