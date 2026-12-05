using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_角色.xlsx";

	private const string TABLE = "SolarSchoolRoleTalk";

	private const string COMMAND = "select BinData from `SolarSchoolRoleTalk` where ActivityId=? and RoleId=? and TalkType=?";

	private const string KEY_PREFIX = "SolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType()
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
			("表名", "SolarSchoolRoleTalk"),
			("语句", "select BinData from `SolarSchoolRoleTalk` where ActivityId=? and RoleId=? and TalkType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolRoleTalk` where ActivityId=? and RoleId=? and TalkType=?");
	}

	public static IReadOnlyList<SolarSchoolRoleTalk>? GetConfigList(int p0ActivityId, int p1RoleId, int p2TalkType, bool useCache = true)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolRoleTalk> readOnlyList = (IReadOnlyList<SolarSchoolRoleTalk>)ConfigCommon.GetConfig($"{"SolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType"}#{p0ActivityId}#{p1RoleId}#{p2TalkType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p1RoleId));
		((List<(string, object)>)(object)LogPair).Add(("TalkType", (object)p2TalkType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2TalkType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SolarSchoolRoleTalk> list = new List<SolarSchoolRoleTalk>();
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
			SolarSchoolRoleTalk rootAsSolarSchoolRoleTalk = SolarSchoolRoleTalk.GetRootAsSolarSchoolRoleTalk(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolRoleTalk);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType"}#{p0ActivityId}#{p1RoleId}#{p2TalkType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
