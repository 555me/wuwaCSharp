using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAchievementCategoryAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_achievement.db";

	private const string FILE = "c.成就.xlsx";

	private const string TABLE = "AchievementCategory";

	private const string COMMAND = "select BinData from `AchievementCategory`";

	private const string KEY_PREFIX = "AchievementCategoryAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAchievementCategoryAll()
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
			("表名", "AchievementCategory"),
			("语句", "select BinData from `AchievementCategory`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_achievement.db", "select BinData from `AchievementCategory`");
	}

	public static IReadOnlyList<AchievementCategory>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AchievementCategory> readOnlyList = (IReadOnlyList<AchievementCategory>)ConfigCommon.GetConfig("AchievementCategoryAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AchievementCategory> list = new List<AchievementCategory>();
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
			AchievementCategory rootAsAchievementCategory = AchievementCategory.GetRootAsAchievementCategory(new ByteBuffer(array));
			list.Add(rootAsAchievementCategory);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AchievementCategoryAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
