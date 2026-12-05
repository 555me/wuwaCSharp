using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleDevPhantomJumpGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roledev.db";

	private const string FILE = "g.共鸣者培养计划.xlsx";

	private const string TABLE = "RoleDevPhantomJumpGroup";

	private const string COMMAND = "select BinData from `RoleDevPhantomJumpGroup`";

	private const string KEY_PREFIX = "RoleDevPhantomJumpGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleDevPhantomJumpGroupAll()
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
			("表名", "RoleDevPhantomJumpGroup"),
			("语句", "select BinData from `RoleDevPhantomJumpGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roledev.db", "select BinData from `RoleDevPhantomJumpGroup`");
	}

	public static IReadOnlyList<RoleDevPhantomJumpGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleDevPhantomJumpGroup> readOnlyList = (IReadOnlyList<RoleDevPhantomJumpGroup>)ConfigCommon.GetConfig("RoleDevPhantomJumpGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleDevPhantomJumpGroup> list = new List<RoleDevPhantomJumpGroup>();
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
			RoleDevPhantomJumpGroup rootAsRoleDevPhantomJumpGroup = RoleDevPhantomJumpGroup.GetRootAsRoleDevPhantomJumpGroup(new ByteBuffer(array));
			list.Add(rootAsRoleDevPhantomJumpGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleDevPhantomJumpGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
