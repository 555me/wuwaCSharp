using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleDevWeaponJumpGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roledev.db";

	private const string FILE = "g.共鸣者培养计划.xlsx";

	private const string TABLE = "RoleDevWeaponJumpGroup";

	private const string COMMAND = "select BinData from `RoleDevWeaponJumpGroup`";

	private const string KEY_PREFIX = "RoleDevWeaponJumpGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleDevWeaponJumpGroupAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roledev.db"),
			("文件", "g.共鸣者培养计划.xlsx"),
			("表名", "RoleDevWeaponJumpGroup"),
			("语句", "select BinData from `RoleDevWeaponJumpGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roledev.db", "select BinData from `RoleDevWeaponJumpGroup`");
	}

	public static IReadOnlyList<RoleDevWeaponJumpGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleDevWeaponJumpGroup> readOnlyList = (IReadOnlyList<RoleDevWeaponJumpGroup>)ConfigCommon.GetConfig("RoleDevWeaponJumpGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleDevWeaponJumpGroup> list = new List<RoleDevWeaponJumpGroup>();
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
			RoleDevWeaponJumpGroup rootAsRoleDevWeaponJumpGroup = RoleDevWeaponJumpGroup.GetRootAsRoleDevWeaponJumpGroup(new ByteBuffer(array));
			list.Add(rootAsRoleDevWeaponJumpGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleDevWeaponJumpGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
