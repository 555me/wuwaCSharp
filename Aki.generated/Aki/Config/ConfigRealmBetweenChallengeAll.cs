using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRealmBetweenChallengeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_realmbetween.db";

	private const string FILE = "q.千岛路书3.5.xlsx";

	private const string TABLE = "RealmBetweenChallenge";

	private const string COMMAND = "select BinData from `RealmBetweenChallenge`";

	private const string KEY_PREFIX = "RealmBetweenChallengeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRealmBetweenChallengeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_realmbetween.db"),
			("文件", "q.千岛路书3.5.xlsx"),
			("表名", "RealmBetweenChallenge"),
			("语句", "select BinData from `RealmBetweenChallenge`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_realmbetween.db", "select BinData from `RealmBetweenChallenge`");
	}

	public static IReadOnlyList<RealmBetweenChallenge>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RealmBetweenChallenge> readOnlyList = (IReadOnlyList<RealmBetweenChallenge>)ConfigCommon.GetConfig("RealmBetweenChallengeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RealmBetweenChallenge> list = new List<RealmBetweenChallenge>();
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
			RealmBetweenChallenge rootAsRealmBetweenChallenge = RealmBetweenChallenge.GetRootAsRealmBetweenChallenge(new ByteBuffer(array));
			list.Add(rootAsRealmBetweenChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RealmBetweenChallengeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
