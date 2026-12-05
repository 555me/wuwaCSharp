using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAiStateMachineConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_aistatemachineconfig.db";

	private const string FILE = "z.战斗/a.AI/a.AI状态机.csv";

	private const string TABLE = "AiStateMachineConfig";

	private const string COMMAND = "select BinData from `AiStateMachineConfig` where Id=?";

	private const string KEY_PREFIX = "AiStateMachineConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAiStateMachineConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_aistatemachineconfig.db"),
			("文件", "z.战斗/a.AI/a.AI状态机.csv"),
			("表名", "AiStateMachineConfig"),
			("语句", "select BinData from `AiStateMachineConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_aistatemachineconfig.db", "select BinData from `AiStateMachineConfig` where Id=?");
	}

	public static AiStateMachineConfig? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("AiStateMachineConfigById#" + p0Id);
			if (configBuffer != null)
			{
				return AiStateMachineConfig.GetRootAsAiStateMachineConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AiStateMachineConfig rootAsAiStateMachineConfig = AiStateMachineConfig.GetRootAsAiStateMachineConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("AiStateMachineConfigById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAiStateMachineConfig;
	}
}
