using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrArchiveTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建_档案馆.xlsx";

	private const string TABLE = "InfrArchiveTask";

	private const string COMMAND = "select BinData from `InfrArchiveTask`";

	private const string KEY_PREFIX = "InfrArchiveTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrArchiveTaskAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_infrastructure.db"),
			("文件", "j.基建_档案馆.xlsx"),
			("表名", "InfrArchiveTask"),
			("语句", "select BinData from `InfrArchiveTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrArchiveTask`");
	}

	public static IReadOnlyList<InfrArchiveTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InfrArchiveTask> readOnlyList = (IReadOnlyList<InfrArchiveTask>)ConfigCommon.GetConfig("InfrArchiveTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InfrArchiveTask> list = new List<InfrArchiveTask>();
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
			InfrArchiveTask rootAsInfrArchiveTask = InfrArchiveTask.GetRootAsInfrArchiveTask(new ByteBuffer(array));
			list.Add(rootAsInfrArchiveTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InfrArchiveTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
