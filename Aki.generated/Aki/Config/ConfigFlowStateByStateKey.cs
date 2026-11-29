using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlowStateByStateKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flowstate.db";

	private const string FILE = "UniverseEditor/Flow/剧情状态_*";

	private const string TABLE = "FlowState";

	private const string COMMAND = "select BinData from `FlowState` where StateKey=?";

	private const string KEY_PREFIX = "FlowStateByStateKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlowStateByStateKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flowstate.db"),
			("文件", "UniverseEditor/Flow/剧情状态_*"),
			("表名", "FlowState"),
			("语句", "select BinData from `FlowState` where StateKey=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flowstate.db", "select BinData from `FlowState` where StateKey=?");
	}

	public static FlowState? GetConfig(string p0StateKey, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("FlowStateByStateKey#" + p0StateKey);
			if (configBuffer != null)
			{
				return FlowState.GetRootAsFlowState(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("StateKey", (object)p0StateKey));
		if (!ConfigCommon.BindString(HandleId, 1, p0StateKey, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FlowState rootAsFlowState = FlowState.GetRootAsFlowState(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("FlowStateByStateKey#" + p0StateKey, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFlowState;
	}
}
