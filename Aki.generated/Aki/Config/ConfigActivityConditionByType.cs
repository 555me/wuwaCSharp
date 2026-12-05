using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityConditionByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitycondition.db";

	private const string FILE = "h.活动条件.xlsx";

	private const string TABLE = "ActivityCondition";

	private const string COMMAND = "select BinData from `ActivityCondition` where Type=?";

	private const string KEY_PREFIX = "ActivityConditionByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityConditionByType()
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
			("表名", "ActivityCondition"),
			("语句", "select BinData from `ActivityCondition` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitycondition.db", "select BinData from `ActivityCondition` where Type=?");
	}

	public static IReadOnlyList<ActivityCondition>? GetConfigList(int p0Type, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivityCondition> readOnlyList = (IReadOnlyList<ActivityCondition>)ConfigCommon.GetConfig($"{"ActivityConditionByType"}#{p0Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ActivityCondition> list = new List<ActivityCondition>();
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
			ActivityCondition rootAsActivityCondition = ActivityCondition.GetRootAsActivityCondition(new ByteBuffer(array));
			list.Add(rootAsActivityCondition);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ActivityConditionByType"}#{p0Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
