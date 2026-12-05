using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBlackSwordChallengeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_blackswordchallenge.db";

	private const string FILE = "h.黑剑挑战.xlsx";

	private const string TABLE = "BlackSwordChallenge";

	private const string COMMAND = "select BinData from `BlackSwordChallenge`";

	private const string KEY_PREFIX = "BlackSwordChallengeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBlackSwordChallengeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_blackswordchallenge.db"),
			("文件", "h.黑剑挑战.xlsx"),
			("表名", "BlackSwordChallenge"),
			("语句", "select BinData from `BlackSwordChallenge`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_blackswordchallenge.db", "select BinData from `BlackSwordChallenge`");
	}

	public static IReadOnlyList<BlackSwordChallenge>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BlackSwordChallenge> readOnlyList = (IReadOnlyList<BlackSwordChallenge>)ConfigCommon.GetConfig("BlackSwordChallengeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BlackSwordChallenge> list = new List<BlackSwordChallenge>();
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
			BlackSwordChallenge rootAsBlackSwordChallenge = BlackSwordChallenge.GetRootAsBlackSwordChallenge(new ByteBuffer(array));
			list.Add(rootAsBlackSwordChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BlackSwordChallengeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
