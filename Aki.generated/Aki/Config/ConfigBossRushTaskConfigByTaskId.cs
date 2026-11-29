using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBossRushTaskConfigByTaskId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bossrushactivity.db";

	private const string FILE = "b.bossrush活动.xlsx";

	private const string TABLE = "BossRushTaskConfig";

	private const string COMMAND = "select BinData from `BossRushTaskConfig` where TaskId=?";

	private const string KEY_PREFIX = "BossRushTaskConfigByTaskId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBossRushTaskConfigByTaskId()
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
			("语句", "select BinData from `BossRushTaskConfig` where TaskId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bossrushactivity.db", "select BinData from `BossRushTaskConfig` where TaskId=?");
	}

	public static BossRushTaskConfig? GetConfig(int p0TaskId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BossRushTaskConfigByTaskId"}#{p0TaskId}");
			if (configBuffer != null)
			{
				return BossRushTaskConfig.GetRootAsBossRushTaskConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TaskId", (object)p0TaskId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TaskId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BossRushTaskConfig rootAsBossRushTaskConfig = BossRushTaskConfig.GetRootAsBossRushTaskConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BossRushTaskConfigByTaskId"}#{p0TaskId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBossRushTaskConfig;
	}
}
