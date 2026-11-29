using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGivebackTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_feedbackreward.db";

	private const string FILE = "l.老玩家回馈.xlsx";

	private const string TABLE = "GivebackTask";

	private const string COMMAND = "select BinData from `GivebackTask`";

	private const string KEY_PREFIX = "GivebackTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGivebackTaskAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_feedbackreward.db"),
			("文件", "l.老玩家回馈.xlsx"),
			("表名", "GivebackTask"),
			("语句", "select BinData from `GivebackTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_feedbackreward.db", "select BinData from `GivebackTask`");
	}

	public static IReadOnlyList<GivebackTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GivebackTask> readOnlyList = (IReadOnlyList<GivebackTask>)ConfigCommon.GetConfig("GivebackTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GivebackTask> list = new List<GivebackTask>();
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
			GivebackTask rootAsGivebackTask = GivebackTask.GetRootAsGivebackTask(new ByteBuffer(array));
			list.Add(rootAsGivebackTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GivebackTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
