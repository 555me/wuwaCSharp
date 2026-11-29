using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEncircleChallengeGroupByDay : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_encircle.db";

	private const string FILE = "j.界面围剿.xlsx";

	private const string TABLE = "EncircleChallengeGroup";

	private const string COMMAND = "select BinData from `EncircleChallengeGroup` where ActivityId=? AND OpenDay=?";

	private const string KEY_PREFIX = "EncircleChallengeGroupByDay";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEncircleChallengeGroupByDay()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_encircle.db"),
			("文件", "j.界面围剿.xlsx"),
			("表名", "EncircleChallengeGroup"),
			("语句", "select BinData from `EncircleChallengeGroup` where ActivityId=? AND OpenDay=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_encircle.db", "select BinData from `EncircleChallengeGroup` where ActivityId=? AND OpenDay=?");
	}

	public static EncircleChallengeGroup? GetConfig(int p0ActivityId, int p1OpenDay, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EncircleChallengeGroupByDay"}#{p0ActivityId}#{p1OpenDay}");
			if (configBuffer != null)
			{
				return EncircleChallengeGroup.GetRootAsEncircleChallengeGroup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("OpenDay", (object)p1OpenDay));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1OpenDay, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EncircleChallengeGroup rootAsEncircleChallengeGroup = EncircleChallengeGroup.GetRootAsEncircleChallengeGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EncircleChallengeGroupByDay"}#{p0ActivityId}#{p1OpenDay}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEncircleChallengeGroup;
	}
}
