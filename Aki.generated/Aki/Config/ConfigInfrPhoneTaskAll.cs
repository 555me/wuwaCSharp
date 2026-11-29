using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrPhoneTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建_档案馆.xlsx";

	private const string TABLE = "InfrPhoneTask";

	private const string COMMAND = "select BinData from `InfrPhoneTask`";

	private const string KEY_PREFIX = "InfrPhoneTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrPhoneTaskAll()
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
			("表名", "InfrPhoneTask"),
			("语句", "select BinData from `InfrPhoneTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrPhoneTask`");
	}

	public static IReadOnlyList<InfrPhoneTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InfrPhoneTask> readOnlyList = (IReadOnlyList<InfrPhoneTask>)ConfigCommon.GetConfig("InfrPhoneTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InfrPhoneTask> list = new List<InfrPhoneTask>();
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
			InfrPhoneTask rootAsInfrPhoneTask = InfrPhoneTask.GetRootAsInfrPhoneTask(new ByteBuffer(array));
			list.Add(rootAsInfrPhoneTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InfrPhoneTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
