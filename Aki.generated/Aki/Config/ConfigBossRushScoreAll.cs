using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBossRushScoreAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bossrushactivity.db";

	private const string FILE = "b.bossrush活动.xlsx";

	private const string TABLE = "BossRushScore";

	private const string COMMAND = "select BinData from `BossRushScore`";

	private const string KEY_PREFIX = "BossRushScoreAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBossRushScoreAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_bossrushactivity.db"),
			("文件", "b.bossrush活动.xlsx"),
			("表名", "BossRushScore"),
			("语句", "select BinData from `BossRushScore`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bossrushactivity.db", "select BinData from `BossRushScore`");
	}

	public static IReadOnlyList<BossRushScore>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BossRushScore> readOnlyList = (IReadOnlyList<BossRushScore>)ConfigCommon.GetConfig("BossRushScoreAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BossRushScore> list = new List<BossRushScore>();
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
			BossRushScore rootAsBossRushScore = BossRushScore.GetRootAsBossRushScore(new ByteBuffer(array));
			list.Add(rootAsBossRushScore);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BossRushScoreAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
