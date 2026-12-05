using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBossRushActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bossrushactivity.db";

	private const string FILE = "b.bossrush活动.xlsx";

	private const string TABLE = "BossRushActivity";

	private const string COMMAND = "select BinData from `BossRushActivity`";

	private const string KEY_PREFIX = "BossRushActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBossRushActivityAll()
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
			("表名", "BossRushActivity"),
			("语句", "select BinData from `BossRushActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bossrushactivity.db", "select BinData from `BossRushActivity`");
	}

	public static IReadOnlyList<BossRushActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BossRushActivity> readOnlyList = (IReadOnlyList<BossRushActivity>)ConfigCommon.GetConfig("BossRushActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BossRushActivity> list = new List<BossRushActivity>();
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
			BossRushActivity rootAsBossRushActivity = BossRushActivity.GetRootAsBossRushActivity(new ByteBuffer(array));
			list.Add(rootAsBossRushActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BossRushActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
