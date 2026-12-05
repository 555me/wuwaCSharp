using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleExpItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role.db";

	private const string FILE = "j.角色.xlsx";

	private const string TABLE = "RoleExpItem";

	private const string COMMAND = "select BinData from `RoleExpItem`";

	private const string KEY_PREFIX = "RoleExpItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleExpItemAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_role.db"),
			("文件", "j.角色.xlsx"),
			("表名", "RoleExpItem"),
			("语句", "select BinData from `RoleExpItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role.db", "select BinData from `RoleExpItem`");
	}

	public static IReadOnlyList<RoleExpItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleExpItem> readOnlyList = (IReadOnlyList<RoleExpItem>)ConfigCommon.GetConfig("RoleExpItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleExpItem> list = new List<RoleExpItem>();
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
			RoleExpItem rootAsRoleExpItem = RoleExpItem.GetRootAsRoleExpItem(new ByteBuffer(array));
			list.Add(rootAsRoleExpItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleExpItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
