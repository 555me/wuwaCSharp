using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityConditionGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitycondition.db";

	private const string FILE = "h.活动条件.xlsx";

	private const string TABLE = "ActivityConditionGroup";

	private const string COMMAND = "select BinData from `ActivityConditionGroup`";

	private const string KEY_PREFIX = "ActivityConditionGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityConditionGroupAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activitycondition.db"),
			("文件", "h.活动条件.xlsx"),
			("表名", "ActivityConditionGroup"),
			("语句", "select BinData from `ActivityConditionGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitycondition.db", "select BinData from `ActivityConditionGroup`");
	}

	public static IReadOnlyList<ActivityConditionGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivityConditionGroup> readOnlyList = (IReadOnlyList<ActivityConditionGroup>)ConfigCommon.GetConfig("ActivityConditionGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ActivityConditionGroup> list = new List<ActivityConditionGroup>();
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
			ActivityConditionGroup rootAsActivityConditionGroup = ActivityConditionGroup.GetRootAsActivityConditionGroup(new ByteBuffer(array));
			list.Add(rootAsActivityConditionGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ActivityConditionGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
