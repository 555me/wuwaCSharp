using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrialRoleInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trial_role.db";

	private const string FILE = "s.试用角色.xlsx";

	private const string TABLE = "TrialRoleInfo";

	private const string COMMAND = "select BinData from `TrialRoleInfo`";

	private const string KEY_PREFIX = "TrialRoleInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrialRoleInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trial_role.db"),
			("文件", "s.试用角色.xlsx"),
			("表名", "TrialRoleInfo"),
			("语句", "select BinData from `TrialRoleInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trial_role.db", "select BinData from `TrialRoleInfo`");
	}

	public static IReadOnlyList<TrialRoleInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrialRoleInfo> readOnlyList = (IReadOnlyList<TrialRoleInfo>)ConfigCommon.GetConfig("TrialRoleInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TrialRoleInfo> list = new List<TrialRoleInfo>();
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
			TrialRoleInfo rootAsTrialRoleInfo = TrialRoleInfo.GetRootAsTrialRoleInfo(new ByteBuffer(array));
			list.Add(rootAsTrialRoleInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TrialRoleInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
