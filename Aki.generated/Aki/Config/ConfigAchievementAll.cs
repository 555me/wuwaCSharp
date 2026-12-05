using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAchievementAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_achievement.db";

	private const string FILE = "c.成就.xlsx";

	private const string TABLE = "Achievement";

	private const string COMMAND = "select BinData from `Achievement`";

	private const string KEY_PREFIX = "AchievementAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAchievementAll()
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
			("表名", "Achievement"),
			("语句", "select BinData from `Achievement`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_achievement.db", "select BinData from `Achievement`");
	}

	public static IReadOnlyList<Achievement>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Achievement> readOnlyList = (IReadOnlyList<Achievement>)ConfigCommon.GetConfig("AchievementAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Achievement> list = new List<Achievement>();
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
			Achievement rootAsAchievement = Achievement.GetRootAsAchievement(new ByteBuffer(array));
			list.Add(rootAsAchievement);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AchievementAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
