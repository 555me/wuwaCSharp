using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSoarChallengeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitymaptravel.db";

	private const string FILE = "d.地图主题活动.xlsx";

	private const string TABLE = "SoarChallenge";

	private const string COMMAND = "select BinData from `SoarChallenge`";

	private const string KEY_PREFIX = "SoarChallengeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSoarChallengeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activitymaptravel.db"),
			("文件", "d.地图主题活动.xlsx"),
			("表名", "SoarChallenge"),
			("语句", "select BinData from `SoarChallenge`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitymaptravel.db", "select BinData from `SoarChallenge`");
	}

	public static IReadOnlyList<SoarChallenge>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SoarChallenge> readOnlyList = (IReadOnlyList<SoarChallenge>)ConfigCommon.GetConfig("SoarChallengeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SoarChallenge> list = new List<SoarChallenge>();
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
			SoarChallenge rootAsSoarChallenge = SoarChallenge.GetRootAsSoarChallenge(new ByteBuffer(array));
			list.Add(rootAsSoarChallenge);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SoarChallengeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
