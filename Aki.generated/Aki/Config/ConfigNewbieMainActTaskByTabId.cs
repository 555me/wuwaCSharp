using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewbieMainActTaskByTabId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newplayersupportactivityv2.db";

	private const string FILE = "x.新手主线奖励新.xlsx";

	private const string TABLE = "NewbieMainActTask";

	private const string COMMAND = "select BinData from `NewbieMainActTask` where TabId=?";

	private const string KEY_PREFIX = "NewbieMainActTaskByTabId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewbieMainActTaskByTabId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newplayersupportactivityv2.db"),
			("文件", "x.新手主线奖励新.xlsx"),
			("表名", "NewbieMainActTask"),
			("语句", "select BinData from `NewbieMainActTask` where TabId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newplayersupportactivityv2.db", "select BinData from `NewbieMainActTask` where TabId=?");
	}

	public static IReadOnlyList<NewbieMainActTask>? GetConfigList(int p0TabId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewbieMainActTask> readOnlyList = (IReadOnlyList<NewbieMainActTask>)ConfigCommon.GetConfig($"{"NewbieMainActTaskByTabId"}#{p0TabId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TabId", (object)p0TabId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TabId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NewbieMainActTask> list = new List<NewbieMainActTask>();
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
			NewbieMainActTask rootAsNewbieMainActTask = NewbieMainActTask.GetRootAsNewbieMainActTask(new ByteBuffer(array));
			list.Add(rootAsNewbieMainActTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NewbieMainActTaskByTabId"}#{p0TabId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
