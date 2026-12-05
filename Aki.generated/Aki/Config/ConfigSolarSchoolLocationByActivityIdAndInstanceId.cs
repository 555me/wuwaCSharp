using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolLocationByActivityIdAndInstanceId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_地点.xlsx";

	private const string TABLE = "SolarSchoolLocation";

	private const string COMMAND = "select BinData from `SolarSchoolLocation` where ActivityId=? And InstanceId=?";

	private const string KEY_PREFIX = "SolarSchoolLocationByActivityIdAndInstanceId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolLocationByActivityIdAndInstanceId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_地点.xlsx"),
			("表名", "SolarSchoolLocation"),
			("语句", "select BinData from `SolarSchoolLocation` where ActivityId=? And InstanceId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolLocation` where ActivityId=? And InstanceId=?");
	}

	public static IReadOnlyList<SolarSchoolLocation>? GetConfigList(int p0ActivityId, int p1InstanceId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolLocation> readOnlyList = (IReadOnlyList<SolarSchoolLocation>)ConfigCommon.GetConfig($"{"SolarSchoolLocationByActivityIdAndInstanceId"}#{p0ActivityId}#{p1InstanceId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("InstanceId", (object)p1InstanceId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1InstanceId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SolarSchoolLocation> list = new List<SolarSchoolLocation>();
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
			SolarSchoolLocation rootAsSolarSchoolLocation = SolarSchoolLocation.GetRootAsSolarSchoolLocation(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolLocation);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SolarSchoolLocationByActivityIdAndInstanceId"}#{p0ActivityId}#{p1InstanceId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
