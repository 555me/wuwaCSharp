using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleInfoByRoleType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role.db";

	private const string FILE = "j.角色.xlsx";

	private const string TABLE = "RoleInfo";

	private const string COMMAND = "select BinData from `RoleInfo` where RoleType=?";

	private const string KEY_PREFIX = "RoleInfoByRoleType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleInfoByRoleType()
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
			("表名", "RoleInfo"),
			("语句", "select BinData from `RoleInfo` where RoleType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role.db", "select BinData from `RoleInfo` where RoleType=?");
	}

	public static IReadOnlyList<RoleInfo>? GetConfigList(int p0RoleType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleInfo> readOnlyList = (IReadOnlyList<RoleInfo>)ConfigCommon.GetConfig($"{"RoleInfoByRoleType"}#{p0RoleType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleType", (object)p0RoleType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RoleInfo> list = new List<RoleInfo>();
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
			RoleInfo rootAsRoleInfo = RoleInfo.GetRootAsRoleInfo(new ByteBuffer(array));
			list.Add(rootAsRoleInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoleInfoByRoleType"}#{p0RoleType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
