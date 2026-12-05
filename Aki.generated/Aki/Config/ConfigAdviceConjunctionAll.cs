using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdviceConjunctionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advice.db";

	private const string FILE = "s.溯言.xlsx";

	private const string TABLE = "AdviceConjunction";

	private const string COMMAND = "select BinData from `AdviceConjunction`";

	private const string KEY_PREFIX = "AdviceConjunctionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdviceConjunctionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_advice.db"),
			("文件", "s.溯言.xlsx"),
			("表名", "AdviceConjunction"),
			("语句", "select BinData from `AdviceConjunction`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advice.db", "select BinData from `AdviceConjunction`");
	}

	public static IReadOnlyList<AdviceConjunction>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdviceConjunction> readOnlyList = (IReadOnlyList<AdviceConjunction>)ConfigCommon.GetConfig("AdviceConjunctionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdviceConjunction> list = new List<AdviceConjunction>();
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
			AdviceConjunction rootAsAdviceConjunction = AdviceConjunction.GetRootAsAdviceConjunction(new ByteBuffer(array));
			list.Add(rootAsAdviceConjunction);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdviceConjunctionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
