using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainRoleConfigByGender : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_main_role_change.db";

	private const string FILE = "z.主角切换.xlsx";

	private const string TABLE = "MainRoleConfig";

	private const string COMMAND = "select BinData from `MainRoleConfig` where Gender = ?";

	private const string KEY_PREFIX = "MainRoleConfigByGender";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainRoleConfigByGender()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_main_role_change.db"),
			("文件", "z.主角切换.xlsx"),
			("表名", "MainRoleConfig"),
			("语句", "select BinData from `MainRoleConfig` where Gender = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_main_role_change.db", "select BinData from `MainRoleConfig` where Gender = ?");
	}

	public static IReadOnlyList<MainRoleConfig>? GetConfigList(int p0Gender, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MainRoleConfig> readOnlyList = (IReadOnlyList<MainRoleConfig>)ConfigCommon.GetConfig($"{"MainRoleConfigByGender"}#{p0Gender}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Gender", (object)p0Gender));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Gender, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MainRoleConfig> list = new List<MainRoleConfig>();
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
			MainRoleConfig rootAsMainRoleConfig = MainRoleConfig.GetRootAsMainRoleConfig(new ByteBuffer(array));
			list.Add(rootAsMainRoleConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MainRoleConfigByGender"}#{p0Gender}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
