using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrialWeaponInfoById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trial_role.db";

	private const string FILE = "s.试用角色.xlsx";

	private const string TABLE = "TrialWeaponInfo";

	private const string COMMAND = "select BinData from `TrialWeaponInfo` where Id = ?";

	private const string KEY_PREFIX = "TrialWeaponInfoById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrialWeaponInfoById()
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
			("语句", "select BinData from `TrialWeaponInfo` where Id = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trial_role.db", "select BinData from `TrialWeaponInfo` where Id = ?");
	}

	public static TrialWeaponInfo? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TrialWeaponInfoById"}#{p0Id}");
			if (configBuffer != null)
			{
				return TrialWeaponInfo.GetRootAsTrialWeaponInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		TrialWeaponInfo rootAsTrialWeaponInfo = TrialWeaponInfo.GetRootAsTrialWeaponInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TrialWeaponInfoById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTrialWeaponInfo;
	}
}
