using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGachaRoleDevelopInsByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gacharoledevelop.db";

	private const string FILE = "d.当期卡池角色养成推荐.xlsx";

	private const string TABLE = "GachaRoleDevelopIns";

	private const string COMMAND = "select BinData from `GachaRoleDevelopIns` where RoleId=?";

	private const string KEY_PREFIX = "GachaRoleDevelopInsByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGachaRoleDevelopInsByRoleId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gacharoledevelop.db"),
			("文件", "d.当期卡池角色养成推荐.xlsx"),
			("表名", "GachaRoleDevelopIns"),
			("语句", "select BinData from `GachaRoleDevelopIns` where RoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gacharoledevelop.db", "select BinData from `GachaRoleDevelopIns` where RoleId=?");
	}

	public static IReadOnlyList<GachaRoleDevelopIns>? GetConfigList(int p0RoleId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GachaRoleDevelopIns> readOnlyList = (IReadOnlyList<GachaRoleDevelopIns>)ConfigCommon.GetConfig($"{"GachaRoleDevelopInsByRoleId"}#{p0RoleId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<GachaRoleDevelopIns> list = new List<GachaRoleDevelopIns>();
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
			GachaRoleDevelopIns rootAsGachaRoleDevelopIns = GachaRoleDevelopIns.GetRootAsGachaRoleDevelopIns(new ByteBuffer(array));
			list.Add(rootAsGachaRoleDevelopIns);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"GachaRoleDevelopInsByRoleId"}#{p0RoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
