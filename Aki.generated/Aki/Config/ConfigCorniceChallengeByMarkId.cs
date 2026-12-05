using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCorniceChallengeByMarkId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cornicechallenge.db";

	private const string FILE = "s.数据收集异常活动.xlsx";

	private const string TABLE = "CorniceChallenge";

	private const string COMMAND = "select BinData from `CorniceChallenge` where MarkId=?";

	private const string KEY_PREFIX = "CorniceChallengeByMarkId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCorniceChallengeByMarkId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_cornicechallenge.db"),
			("文件", "s.数据收集异常活动.xlsx"),
			("表名", "CorniceChallenge"),
			("语句", "select BinData from `CorniceChallenge` where MarkId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cornicechallenge.db", "select BinData from `CorniceChallenge` where MarkId=?");
	}

	public static CorniceChallenge? GetConfig(int p0MarkId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CorniceChallengeByMarkId"}#{p0MarkId}");
			if (configBuffer != null)
			{
				return CorniceChallenge.GetRootAsCorniceChallenge(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MarkId", (object)p0MarkId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MarkId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CorniceChallenge rootAsCorniceChallenge = CorniceChallenge.GetRootAsCorniceChallenge(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CorniceChallengeByMarkId"}#{p0MarkId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCorniceChallenge;
	}
}
