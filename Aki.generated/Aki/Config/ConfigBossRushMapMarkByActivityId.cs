using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBossRushMapMarkByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bossrushactivity.db";

	private const string FILE = "b.bossrush活动.xlsx";

	private const string TABLE = "BossRushMapMark";

	private const string COMMAND = "select BinData from `BossRushMapMark` where ActivityId=?";

	private const string KEY_PREFIX = "BossRushMapMarkByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBossRushMapMarkByActivityId()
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
			("表名", "BossRushMapMark"),
			("语句", "select BinData from `BossRushMapMark` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bossrushactivity.db", "select BinData from `BossRushMapMark` where ActivityId=?");
	}

	public static BossRushMapMark? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BossRushMapMarkByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return BossRushMapMark.GetRootAsBossRushMapMark(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BossRushMapMark rootAsBossRushMapMark = BossRushMapMark.GetRootAsBossRushMapMark(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BossRushMapMarkByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBossRushMapMark;
	}
}
