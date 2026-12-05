using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAvignonTaskByStageId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_avignon.db";

	private const string FILE = "a.阿维纽林神学院.xlsx";

	private const string TABLE = "AvignonTask";

	private const string COMMAND = "select BinData from `AvignonTask` where Step=?";

	private const string KEY_PREFIX = "AvignonTaskByStageId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAvignonTaskByStageId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_avignon.db"),
			("文件", "a.阿维纽林神学院.xlsx"),
			("表名", "AvignonTask"),
			("语句", "select BinData from `AvignonTask` where Step=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_avignon.db", "select BinData from `AvignonTask` where Step=?");
	}

	public static IReadOnlyList<AvignonTask>? GetConfigList(int p0Step, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AvignonTask> readOnlyList = (IReadOnlyList<AvignonTask>)ConfigCommon.GetConfig($"{"AvignonTaskByStageId"}#{p0Step}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Step", (object)p0Step));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Step, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AvignonTask> list = new List<AvignonTask>();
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
			AvignonTask rootAsAvignonTask = AvignonTask.GetRootAsAvignonTask(new ByteBuffer(array));
			list.Add(rootAsAvignonTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AvignonTaskByStageId"}#{p0Step}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
