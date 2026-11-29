using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAiBattleWanderGroupById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ai.db";

	private const string FILE = "a.AI战斗游荡.xlsx";

	private const string TABLE = "AiBattleWanderGroup";

	private const string COMMAND = "select BinData from `AiBattleWanderGroup` where Id=?";

	private const string KEY_PREFIX = "AiBattleWanderGroupById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAiBattleWanderGroupById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ai.db"),
			("文件", "a.AI战斗游荡.xlsx"),
			("表名", "AiBattleWanderGroup"),
			("语句", "select BinData from `AiBattleWanderGroup` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ai.db", "select BinData from `AiBattleWanderGroup` where Id=?");
	}

	public static AiBattleWanderGroup? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AiBattleWanderGroupById"}#{p0Id}");
			if (configBuffer != null)
			{
				return AiBattleWanderGroup.GetRootAsAiBattleWanderGroup(configBuffer);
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
		AiBattleWanderGroup rootAsAiBattleWanderGroup = AiBattleWanderGroup.GetRootAsAiBattleWanderGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AiBattleWanderGroupById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAiBattleWanderGroup;
	}
}
