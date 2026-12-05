using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWuWuWeekTaskByWrapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwutask.db";

	private const string FILE = "w.呜呜签到.xlsx";

	private const string TABLE = "WuWuWeekTask";

	private const string COMMAND = "select BinData from `WuWuWeekTask` where WrapId=?";

	private const string KEY_PREFIX = "WuWuWeekTaskByWrapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWuWuWeekTaskByWrapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wuwutask.db"),
			("文件", "w.呜呜签到.xlsx"),
			("表名", "WuWuWeekTask"),
			("语句", "select BinData from `WuWuWeekTask` where WrapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwutask.db", "select BinData from `WuWuWeekTask` where WrapId=?");
	}

	public static IReadOnlyList<WuWuWeekTask>? GetConfigList(int p0WrapId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WuWuWeekTask> readOnlyList = (IReadOnlyList<WuWuWeekTask>)ConfigCommon.GetConfig($"{"WuWuWeekTaskByWrapId"}#{p0WrapId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("WrapId", (object)p0WrapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0WrapId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WuWuWeekTask> list = new List<WuWuWeekTask>();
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
			WuWuWeekTask rootAsWuWuWeekTask = WuWuWeekTask.GetRootAsWuWuWeekTask(new ByteBuffer(array));
			list.Add(rootAsWuWuWeekTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WuWuWeekTaskByWrapId"}#{p0WrapId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
