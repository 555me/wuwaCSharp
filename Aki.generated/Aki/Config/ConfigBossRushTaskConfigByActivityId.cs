using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBossRushTaskConfigByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bossrushactivity.db";

	private const string FILE = "b.bossrush活动.xlsx";

	private const string TABLE = "BossRushTaskConfig";

	private const string COMMAND = "select BinData from `BossRushTaskConfig` where ActivityId=?";

	private const string KEY_PREFIX = "BossRushTaskConfigByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBossRushTaskConfigByActivityId()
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
			("表名", "BossRushTaskConfig"),
			("语句", "select BinData from `BossRushTaskConfig` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bossrushactivity.db", "select BinData from `BossRushTaskConfig` where ActivityId=?");
	}

	public static IReadOnlyList<BossRushTaskConfig>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BossRushTaskConfig> readOnlyList = (IReadOnlyList<BossRushTaskConfig>)ConfigCommon.GetConfig($"{"BossRushTaskConfigByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BossRushTaskConfig> list = new List<BossRushTaskConfig>();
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
			BossRushTaskConfig rootAsBossRushTaskConfig = BossRushTaskConfig.GetRootAsBossRushTaskConfig(new ByteBuffer(array));
			list.Add(rootAsBossRushTaskConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BossRushTaskConfigByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
