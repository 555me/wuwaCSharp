using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigResonantChainByGroupIdAndNodeType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_resonate_chain.db";

	private const string FILE = "g.共鸣链.xlsx";

	private const string TABLE = "ResonantChain";

	private const string COMMAND = "select BinData from `ResonantChain` where GroupId=? AND NodeType=?";

	private const string KEY_PREFIX = "ResonantChainByGroupIdAndNodeType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigResonantChainByGroupIdAndNodeType()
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
			("语句", "select BinData from `ResonantChain` where GroupId=? AND NodeType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_resonate_chain.db", "select BinData from `ResonantChain` where GroupId=? AND NodeType=?");
	}

	public static IReadOnlyList<ResonantChain>? GetConfigList(int p0GroupId, int p1NodeType, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ResonantChain> readOnlyList = (IReadOnlyList<ResonantChain>)ConfigCommon.GetConfig($"{"ResonantChainByGroupIdAndNodeType"}#{p0GroupId}#{p1NodeType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		((List<(string, object)>)(object)LogPair).Add(("NodeType", (object)p1NodeType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1NodeType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ResonantChain> list = new List<ResonantChain>();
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
			ResonantChain rootAsResonantChain = ResonantChain.GetRootAsResonantChain(new ByteBuffer(array));
			list.Add(rootAsResonantChain);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ResonantChainByGroupIdAndNodeType"}#{p0GroupId}#{p1NodeType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
