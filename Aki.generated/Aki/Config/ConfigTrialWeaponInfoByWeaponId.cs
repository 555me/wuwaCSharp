using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrialWeaponInfoByWeaponId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trial_role.db";

	private const string FILE = "s.试用角色.xlsx";

	private const string TABLE = "TrialWeaponInfo";

	private const string COMMAND = "select BinData from `TrialWeaponInfo` where WeaponId = ?";

	private const string KEY_PREFIX = "TrialWeaponInfoByWeaponId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrialWeaponInfoByWeaponId()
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
			("表名", "TrialWeaponInfo"),
			("语句", "select BinData from `TrialWeaponInfo` where WeaponId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trial_role.db", "select BinData from `TrialWeaponInfo` where WeaponId = ?");
	}

	public static IReadOnlyList<TrialWeaponInfo>? GetConfigList(int p0WeaponId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrialWeaponInfo> readOnlyList = (IReadOnlyList<TrialWeaponInfo>)ConfigCommon.GetConfig($"{"TrialWeaponInfoByWeaponId"}#{p0WeaponId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("WeaponId", (object)p0WeaponId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0WeaponId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TrialWeaponInfo> list = new List<TrialWeaponInfo>();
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
			TrialWeaponInfo rootAsTrialWeaponInfo = TrialWeaponInfo.GetRootAsTrialWeaponInfo(new ByteBuffer(array));
			list.Add(rootAsTrialWeaponInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TrialWeaponInfoByWeaponId"}#{p0WeaponId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
