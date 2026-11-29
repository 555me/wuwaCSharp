using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleBreachByBreachGroupIdAndBreachLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role_level.db";

	private const string FILE = "j.角色升级突破.xlsx";

	private const string TABLE = "RoleBreach";

	private const string COMMAND = "select BinData from `RoleBreach` where BreachGroupId=? AND BreachLevel=?";

	private const string KEY_PREFIX = "RoleBreachByBreachGroupIdAndBreachLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleBreachByBreachGroupIdAndBreachLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_role_level.db"),
			("文件", "j.角色升级突破.xlsx"),
			("表名", "RoleBreach"),
			("语句", "select BinData from `RoleBreach` where BreachGroupId=? AND BreachLevel=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role_level.db", "select BinData from `RoleBreach` where BreachGroupId=? AND BreachLevel=?");
	}

	public static RoleBreach? GetConfig(int p0BreachGroupId, int p1BreachLevel, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleBreachByBreachGroupIdAndBreachLevel"}#{p0BreachGroupId}#{p1BreachLevel}");
			if (configBuffer != null)
			{
				return RoleBreach.GetRootAsRoleBreach(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BreachGroupId", (object)p0BreachGroupId));
		((List<(string, object)>)(object)LogPair).Add(("BreachLevel", (object)p1BreachLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BreachGroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1BreachLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleBreach rootAsRoleBreach = RoleBreach.GetRootAsRoleBreach(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleBreachByBreachGroupIdAndBreachLevel"}#{p0BreachGroupId}#{p1BreachLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleBreach;
	}
}
