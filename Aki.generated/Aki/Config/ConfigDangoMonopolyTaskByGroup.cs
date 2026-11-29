using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoMonopolyTaskByGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangomonopoly.db";

	private const string FILE = "t.团子大富翁.xlsx";

	private const string TABLE = "DangoMonopolyTask";

	private const string COMMAND = "select BinData from `DangoMonopolyTask` where TaskGroupId=?";

	private const string KEY_PREFIX = "DangoMonopolyTaskByGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoMonopolyTaskByGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangomonopoly.db"),
			("文件", "t.团子大富翁.xlsx"),
			("表名", "DangoMonopolyTask"),
			("语句", "select BinData from `DangoMonopolyTask` where TaskGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangomonopoly.db", "select BinData from `DangoMonopolyTask` where TaskGroupId=?");
	}

	public static IReadOnlyList<DangoMonopolyTask>? GetConfigList(int p0TaskGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoMonopolyTask> readOnlyList = (IReadOnlyList<DangoMonopolyTask>)ConfigCommon.GetConfig($"{"DangoMonopolyTaskByGroup"}#{p0TaskGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TaskGroupId", (object)p0TaskGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TaskGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DangoMonopolyTask> list = new List<DangoMonopolyTask>();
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
			DangoMonopolyTask rootAsDangoMonopolyTask = DangoMonopolyTask.GetRootAsDangoMonopolyTask(new ByteBuffer(array));
			list.Add(rootAsDangoMonopolyTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DangoMonopolyTaskByGroup"}#{p0TaskGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
