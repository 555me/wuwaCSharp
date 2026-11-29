using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleBreachByBreachGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role_level.db";

	private const string FILE = "j.角色升级突破.xlsx";

	private const string TABLE = "RoleBreach";

	private const string COMMAND = "select BinData from `RoleBreach` where BreachGroupId=?";

	private const string KEY_PREFIX = "RoleBreachByBreachGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleBreachByBreachGroupId()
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
			("语句", "select BinData from `RoleBreach` where BreachGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role_level.db", "select BinData from `RoleBreach` where BreachGroupId=?");
	}

	public static IReadOnlyList<RoleBreach>? GetConfigList(int p0BreachGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleBreach> readOnlyList = (IReadOnlyList<RoleBreach>)ConfigCommon.GetConfig($"{"RoleBreachByBreachGroupId"}#{p0BreachGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BreachGroupId", (object)p0BreachGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BreachGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RoleBreach> list = new List<RoleBreach>();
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
			RoleBreach rootAsRoleBreach = RoleBreach.GetRootAsRoleBreach(new ByteBuffer(array));
			list.Add(rootAsRoleBreach);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoleBreachByBreachGroupId"}#{p0BreachGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
