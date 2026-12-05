using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigParkourChallengeById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_parkourchallenge.db";

	private const string FILE = "p.跑酷挑战.xlsx";

	private const string TABLE = "ParkourChallenge";

	private const string COMMAND = "select BinData from `ParkourChallenge` where Id=?";

	private const string KEY_PREFIX = "ParkourChallengeById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigParkourChallengeById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_parkourchallenge.db"),
			("文件", "p.跑酷挑战.xlsx"),
			("表名", "ParkourChallenge"),
			("语句", "select BinData from `ParkourChallenge` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_parkourchallenge.db", "select BinData from `ParkourChallenge` where Id=?");
	}

	public static ParkourChallenge? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ParkourChallengeById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ParkourChallenge.GetRootAsParkourChallenge(configBuffer);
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
		ParkourChallenge rootAsParkourChallenge = ParkourChallenge.GetRootAsParkourChallenge(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ParkourChallengeById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsParkourChallenge;
	}
}
