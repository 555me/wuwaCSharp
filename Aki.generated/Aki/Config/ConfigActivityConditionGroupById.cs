using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityConditionGroupById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitycondition.db";

	private const string FILE = "h.活动条件.xlsx";

	private const string TABLE = "ActivityConditionGroup";

	private const string COMMAND = "select BinData from `ActivityConditionGroup` where Id=?";

	private const string KEY_PREFIX = "ActivityConditionGroupById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityConditionGroupById()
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
			("语句", "select BinData from `ActivityConditionGroup` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitycondition.db", "select BinData from `ActivityConditionGroup` where Id=?");
	}

	public static ActivityConditionGroup? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ActivityConditionGroupById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ActivityConditionGroup.GetRootAsActivityConditionGroup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ActivityConditionGroup rootAsActivityConditionGroup = ActivityConditionGroup.GetRootAsActivityConditionGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ActivityConditionGroupById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsActivityConditionGroup;
	}
}
