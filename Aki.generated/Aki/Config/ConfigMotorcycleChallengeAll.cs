using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorcycleChallengeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roadbook.db";

	private const string FILE = "q.千岛路书3.0.xlsx";

	private const string TABLE = "MotorcycleChallenge";

	private const string COMMAND = "select BinData from `MotorcycleChallenge`";

	private const string KEY_PREFIX = "MotorcycleChallengeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorcycleChallengeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roadbook.db"),
			("文件", "q.千岛路书3.0.xlsx"),
			("表名", "MotorcycleChallenge"),
			("语句", "select BinData from `MotorcycleChallenge`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roadbook.db", "select BinData from `MotorcycleChallenge`");
	}

	public static IReadOnlyList<MotorcycleChallenge>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorcycleChallenge> readOnlyList = (IReadOnlyList<MotorcycleChallenge>)ConfigCommon.GetConfig("MotorcycleChallengeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorcycleChallenge> list = new List<MotorcycleChallenge>();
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
			MotorcycleChallenge rootAsMotorcycleChallenge = MotorcycleChallenge.GetRootAsMotorcycleChallenge(new ByteBuffer(array));
			list.Add(rootAsMotorcycleChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorcycleChallengeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
