using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigResonantChainByGroupIdAndGroupIndex : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_resonate_chain.db";

	private const string FILE = "g.共鸣链.xlsx";

	private const string TABLE = "ResonantChain";

	private const string COMMAND = "select BinData from `ResonantChain` where GroupId=? AND GroupIndex=?";

	private const string KEY_PREFIX = "ResonantChainByGroupIdAndGroupIndex";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigResonantChainByGroupIdAndGroupIndex()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_resonate_chain.db"),
			("文件", "g.共鸣链.xlsx"),
			("表名", "ResonantChain"),
			("语句", "select BinData from `ResonantChain` where GroupId=? AND GroupIndex=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_resonate_chain.db", "select BinData from `ResonantChain` where GroupId=? AND GroupIndex=?");
	}

	public static ResonantChain? GetConfig(int p0GroupId, int p1GroupIndex, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ResonantChainByGroupIdAndGroupIndex"}#{p0GroupId}#{p1GroupIndex}");
			if (configBuffer != null)
			{
				return ResonantChain.GetRootAsResonantChain(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		((List<(string, object)>)(object)LogPair).Add(("GroupIndex", (object)p1GroupIndex));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GroupIndex, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ResonantChain rootAsResonantChain = ResonantChain.GetRootAsResonantChain(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ResonantChainByGroupIdAndGroupIndex"}#{p0GroupId}#{p1GroupIndex}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsResonantChain;
	}
}
