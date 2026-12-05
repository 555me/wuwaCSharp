using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueRoomShowConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rogue.db";

	private const string FILE = "r.肉鸽.xlsx";

	private const string TABLE = "RogueRoomShowConfig";

	private const string COMMAND = "select BinData from `RogueRoomShowConfig` where BehaviorTree=?";

	private const string KEY_PREFIX = "RogueRoomShowConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueRoomShowConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rogue.db"),
			("文件", "r.肉鸽.xlsx"),
			("表名", "RogueRoomShowConfig"),
			("语句", "select BinData from `RogueRoomShowConfig` where BehaviorTree=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rogue.db", "select BinData from `RogueRoomShowConfig` where BehaviorTree=?");
	}

	public static RogueRoomShowConfig? GetConfig(int p0BehaviorTree, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RogueRoomShowConfigById"}#{p0BehaviorTree}");
			if (configBuffer != null)
			{
				return RogueRoomShowConfig.GetRootAsRogueRoomShowConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BehaviorTree", (object)p0BehaviorTree));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BehaviorTree, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RogueRoomShowConfig rootAsRogueRoomShowConfig = RogueRoomShowConfig.GetRootAsRogueRoomShowConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RogueRoomShowConfigById"}#{p0BehaviorTree}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRogueRoomShowConfig;
	}
}
