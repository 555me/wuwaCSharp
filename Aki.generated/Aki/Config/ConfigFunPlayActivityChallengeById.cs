using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFunPlayActivityChallengeById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityfunplay.db";

	private const string FILE = "q.趣味玩法活动.xlsx";

	private const string TABLE = "FunPlayActivityChallenge";

	private const string COMMAND = "select BinData from `FunPlayActivityChallenge` where Id=?";

	private const string KEY_PREFIX = "FunPlayActivityChallengeById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFunPlayActivityChallengeById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activityfunplay.db"),
			("文件", "q.趣味玩法活动.xlsx"),
			("表名", "FunPlayActivityChallenge"),
			("语句", "select BinData from `FunPlayActivityChallenge` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityfunplay.db", "select BinData from `FunPlayActivityChallenge` where Id=?");
	}

	public static FunPlayActivityChallenge? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FunPlayActivityChallengeById"}#{p0Id}");
			if (configBuffer != null)
			{
				return FunPlayActivityChallenge.GetRootAsFunPlayActivityChallenge(configBuffer);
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
		FunPlayActivityChallenge rootAsFunPlayActivityChallenge = FunPlayActivityChallenge.GetRootAsFunPlayActivityChallenge(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FunPlayActivityChallengeById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFunPlayActivityChallenge;
	}
}
