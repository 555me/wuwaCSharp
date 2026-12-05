using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAchievementStarLevelByLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_achievement.db";

	private const string FILE = "c.成就.xlsx";

	private const string TABLE = "AchievementStarLevel";

	private const string COMMAND = "select BinData from `AchievementStarLevel` where Level=?";

	private const string KEY_PREFIX = "AchievementStarLevelByLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAchievementStarLevelByLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_achievement.db"),
			("文件", "c.成就.xlsx"),
			("表名", "AchievementStarLevel"),
			("语句", "select BinData from `AchievementStarLevel` where Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_achievement.db", "select BinData from `AchievementStarLevel` where Level=?");
	}

	public static AchievementStarLevel? GetConfig(int p0Level, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AchievementStarLevelByLevel"}#{p0Level}");
			if (configBuffer != null)
			{
				return AchievementStarLevel.GetRootAsAchievementStarLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AchievementStarLevel rootAsAchievementStarLevel = AchievementStarLevel.GetRootAsAchievementStarLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AchievementStarLevelByLevel"}#{p0Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAchievementStarLevel;
	}
}
