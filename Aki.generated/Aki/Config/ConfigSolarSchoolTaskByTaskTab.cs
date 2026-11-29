using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolTaskByTaskTab : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_局外结局.xlsx";

	private const string TABLE = "SolarSchoolTask";

	private const string COMMAND = "select BinData from `SolarSchoolTask` where TaskTab=?";

	private const string KEY_PREFIX = "SolarSchoolTaskByTaskTab";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolTaskByTaskTab()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_局外结局.xlsx"),
			("表名", "SolarSchoolTask"),
			("语句", "select BinData from `SolarSchoolTask` where TaskTab=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolTask` where TaskTab=?");
	}

	public static IReadOnlyList<SolarSchoolTask>? GetConfigList(int p0TaskTab, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolTask> readOnlyList = (IReadOnlyList<SolarSchoolTask>)ConfigCommon.GetConfig($"{"SolarSchoolTaskByTaskTab"}#{p0TaskTab}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TaskTab", (object)p0TaskTab));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TaskTab, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SolarSchoolTask> list = new List<SolarSchoolTask>();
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
			SolarSchoolTask rootAsSolarSchoolTask = SolarSchoolTask.GetRootAsSolarSchoolTask(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SolarSchoolTaskByTaskTab"}#{p0TaskTab}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
