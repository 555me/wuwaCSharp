using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigArchipelagoChallengeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_archipelago.db";

	private const string FILE = "q.千岛路书4.0.xlsx";

	private const string TABLE = "ArchipelagoChallenge";

	private const string COMMAND = "select BinData from `ArchipelagoChallenge`";

	private const string KEY_PREFIX = "ArchipelagoChallengeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigArchipelagoChallengeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_archipelago.db"),
			("文件", "q.千岛路书4.0.xlsx"),
			("表名", "ArchipelagoChallenge"),
			("语句", "select BinData from `ArchipelagoChallenge`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_archipelago.db", "select BinData from `ArchipelagoChallenge`");
	}

	public static IReadOnlyList<ArchipelagoChallenge>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ArchipelagoChallenge> readOnlyList = (IReadOnlyList<ArchipelagoChallenge>)ConfigCommon.GetConfig("ArchipelagoChallengeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ArchipelagoChallenge> list = new List<ArchipelagoChallenge>();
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
			ArchipelagoChallenge rootAsArchipelagoChallenge = ArchipelagoChallenge.GetRootAsArchipelagoChallenge(new ByteBuffer(array));
			list.Add(rootAsArchipelagoChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ArchipelagoChallengeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
