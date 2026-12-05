using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolRoleFavorLevelByRoleIdAndFavorLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_角色.xlsx";

	private const string TABLE = "SolarSchoolRoleFavorLevel";

	private const string COMMAND = "select BinData from `SolarSchoolRoleFavorLevel` where RoleId=? AND FavorLevel=?";

	private const string KEY_PREFIX = "SolarSchoolRoleFavorLevelByRoleIdAndFavorLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolRoleFavorLevelByRoleIdAndFavorLevel()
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
			("语句", "select BinData from `SolarSchoolRoleFavorLevel` where RoleId=? AND FavorLevel=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolRoleFavorLevel` where RoleId=? AND FavorLevel=?");
	}

	public static SolarSchoolRoleFavorLevel? GetConfig(int p0RoleId, int p1FavorLevel, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SolarSchoolRoleFavorLevelByRoleIdAndFavorLevel"}#{p0RoleId}#{p1FavorLevel}");
			if (configBuffer != null)
			{
				return SolarSchoolRoleFavorLevel.GetRootAsSolarSchoolRoleFavorLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		((List<(string, object)>)(object)LogPair).Add(("FavorLevel", (object)p1FavorLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1FavorLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		SolarSchoolRoleFavorLevel rootAsSolarSchoolRoleFavorLevel = SolarSchoolRoleFavorLevel.GetRootAsSolarSchoolRoleFavorLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SolarSchoolRoleFavorLevelByRoleIdAndFavorLevel"}#{p0RoleId}#{p1FavorLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSolarSchoolRoleFavorLevel;
	}
}
