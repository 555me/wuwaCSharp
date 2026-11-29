using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDropCatchRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dropcatch.db";

	private const string FILE = "j.接金币活动.xlsx";

	private const string TABLE = "DropCatchRole";

	private const string COMMAND = "select BinData from `DropCatchRole`";

	private const string KEY_PREFIX = "DropCatchRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDropCatchRoleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dropcatch.db"),
			("文件", "j.接金币活动.xlsx"),
			("表名", "DropCatchRole"),
			("语句", "select BinData from `DropCatchRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dropcatch.db", "select BinData from `DropCatchRole`");
	}

	public static IReadOnlyList<DropCatchRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DropCatchRole> readOnlyList = (IReadOnlyList<DropCatchRole>)ConfigCommon.GetConfig("DropCatchRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DropCatchRole> list = new List<DropCatchRole>();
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
			DropCatchRole rootAsDropCatchRole = DropCatchRole.GetRootAsDropCatchRole(new ByteBuffer(array));
			list.Add(rootAsDropCatchRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DropCatchRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
