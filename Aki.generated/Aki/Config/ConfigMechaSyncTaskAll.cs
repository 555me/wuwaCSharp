using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaSyncTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechasync.db";

	private const string FILE = "j.机甲同步活动.xlsx";

	private const string TABLE = "MechaSyncTask";

	private const string COMMAND = "select BinData from `MechaSyncTask`";

	private const string KEY_PREFIX = "MechaSyncTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaSyncTaskAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechasync.db"),
			("文件", "j.机甲同步活动.xlsx"),
			("表名", "MechaSyncTask"),
			("语句", "select BinData from `MechaSyncTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechasync.db", "select BinData from `MechaSyncTask`");
	}

	public static IReadOnlyList<MechaSyncTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaSyncTask> readOnlyList = (IReadOnlyList<MechaSyncTask>)ConfigCommon.GetConfig("MechaSyncTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaSyncTask> list = new List<MechaSyncTask>();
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
			MechaSyncTask rootAsMechaSyncTask = MechaSyncTask.GetRootAsMechaSyncTask(new ByteBuffer(array));
			list.Add(rootAsMechaSyncTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaSyncTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
