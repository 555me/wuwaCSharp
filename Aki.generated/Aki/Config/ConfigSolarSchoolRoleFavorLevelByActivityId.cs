using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolRoleFavorLevelByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_角色.xlsx";

	private const string TABLE = "SolarSchoolRoleFavorLevel";

	private const string COMMAND = "select BinData from `SolarSchoolRoleFavorLevel` where ActivityId=?";

	private const string KEY_PREFIX = "SolarSchoolRoleFavorLevelByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolRoleFavorLevelByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_角色.xlsx"),
			("表名", "SolarSchoolRoleFavorLevel"),
			("语句", "select BinData from `SolarSchoolRoleFavorLevel` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolRoleFavorLevel` where ActivityId=?");
	}

	public static IReadOnlyList<SolarSchoolRoleFavorLevel>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolRoleFavorLevel> readOnlyList = (IReadOnlyList<SolarSchoolRoleFavorLevel>)ConfigCommon.GetConfig($"{"SolarSchoolRoleFavorLevelByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SolarSchoolRoleFavorLevel> list = new List<SolarSchoolRoleFavorLevel>();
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
			SolarSchoolRoleFavorLevel rootAsSolarSchoolRoleFavorLevel = SolarSchoolRoleFavorLevel.GetRootAsSolarSchoolRoleFavorLevel(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolRoleFavorLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SolarSchoolRoleFavorLevelByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
