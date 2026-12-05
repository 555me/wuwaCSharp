using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleQuestByRoleIdAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rolequest.db";

	private const string FILE = "j.角色任务.xlsx";

	private const string TABLE = "RoleQuest";

	private const string COMMAND = "select BinData from `RoleQuest` where RoleId =?";

	private const string KEY_PREFIX = "RoleQuestByRoleIdAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleQuestByRoleIdAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rolequest.db"),
			("文件", "j.角色任务.xlsx"),
			("表名", "RoleQuest"),
			("语句", "select BinData from `RoleQuest` where RoleId =?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rolequest.db", "select BinData from `RoleQuest` where RoleId =?");
	}

	public static IReadOnlyList<RoleQuest>? GetConfigList(int p0RoleId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleQuest> readOnlyList = (IReadOnlyList<RoleQuest>)ConfigCommon.GetConfig($"{"RoleQuestByRoleIdAll"}#{p0RoleId}");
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
		List<RoleQuest> list = new List<RoleQuest>();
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
			RoleQuest rootAsRoleQuest = RoleQuest.GetRootAsRoleQuest(new ByteBuffer(array));
			list.Add(rootAsRoleQuest);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoleQuestByRoleIdAll"}#{p0RoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
