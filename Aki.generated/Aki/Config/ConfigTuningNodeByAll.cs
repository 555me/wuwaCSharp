using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTuningNodeByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tuningnode.db";

	private const string FILE = "k.可视化编辑/c.Csv/t.调律台音符/*.csv*";

	private const string TABLE = "TuningNode";

	private const string COMMAND = "select BinData from `TuningNode`";

	private const string KEY_PREFIX = "TuningNodeByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTuningNodeByAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tuningnode.db"),
			("文件", "k.可视化编辑/c.Csv/t.调律台音符/*.csv*"),
			("表名", "TuningNode"),
			("语句", "select BinData from `TuningNode`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tuningnode.db", "select BinData from `TuningNode`");
	}

	public static IReadOnlyList<TuningNode>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TuningNode> readOnlyList = (IReadOnlyList<TuningNode>)ConfigCommon.GetConfig("TuningNodeByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TuningNode> list = new List<TuningNode>();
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
			TuningNode rootAsTuningNode = TuningNode.GetRootAsTuningNode(new ByteBuffer(array));
			list.Add(rootAsTuningNode);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TuningNodeByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
