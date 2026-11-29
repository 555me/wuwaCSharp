using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigStateMachinePreloadByFsmKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_state_machine_preload.db";

	private const string FILE = "Preload/StateMachinePreload.csv";

	private const string TABLE = "StateMachinePreload";

	private const string COMMAND = "select BinData from `StateMachinePreload` where FsmKey=?";

	private const string KEY_PREFIX = "StateMachinePreloadByFsmKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigStateMachinePreloadByFsmKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_state_machine_preload.db"),
			("文件", "Preload/StateMachinePreload.csv"),
			("表名", "StateMachinePreload"),
			("语句", "select BinData from `StateMachinePreload` where FsmKey=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_state_machine_preload.db", "select BinData from `StateMachinePreload` where FsmKey=?");
	}

	public static StateMachinePreload? GetConfig(string p0FsmKey, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("StateMachinePreloadByFsmKey#" + p0FsmKey);
			if (configBuffer != null)
			{
				return StateMachinePreload.GetRootAsStateMachinePreload(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FsmKey", (object)p0FsmKey));
		if (!ConfigCommon.BindString(HandleId, 1, p0FsmKey, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		StateMachinePreload rootAsStateMachinePreload = StateMachinePreload.GetRootAsStateMachinePreload(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("StateMachinePreloadByFsmKey#" + p0FsmKey, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsStateMachinePreload;
	}
}
