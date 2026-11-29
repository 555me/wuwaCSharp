using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAchievementGroupByCategory : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_achievement.db";

	private const string FILE = "c.成就.xlsx";

	private const string TABLE = "AchievementGroup";

	private const string COMMAND = "select BinData from `AchievementGroup` where Category=?";

	private const string KEY_PREFIX = "AchievementGroupByCategory";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAchievementGroupByCategory()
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
			("表名", "AchievementGroup"),
			("语句", "select BinData from `AchievementGroup` where Category=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_achievement.db", "select BinData from `AchievementGroup` where Category=?");
	}

	public static IReadOnlyList<AchievementGroup>? GetConfigList(int p0Category, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AchievementGroup> readOnlyList = (IReadOnlyList<AchievementGroup>)ConfigCommon.GetConfig($"{"AchievementGroupByCategory"}#{p0Category}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Category", (object)p0Category));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Category, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AchievementGroup> list = new List<AchievementGroup>();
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
			AchievementGroup rootAsAchievementGroup = AchievementGroup.GetRootAsAchievementGroup(new ByteBuffer(array));
			list.Add(rootAsAchievementGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AchievementGroupByCategory"}#{p0Category}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
