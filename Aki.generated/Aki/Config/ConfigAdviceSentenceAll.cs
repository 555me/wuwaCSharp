using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdviceSentenceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advice.db";

	private const string FILE = "s.溯言.xlsx";

	private const string TABLE = "AdviceSentence";

	private const string COMMAND = "select BinData from `AdviceSentence`";

	private const string KEY_PREFIX = "AdviceSentenceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdviceSentenceAll()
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
			("表名", "AdviceSentence"),
			("语句", "select BinData from `AdviceSentence`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advice.db", "select BinData from `AdviceSentence`");
	}

	public static IReadOnlyList<AdviceSentence>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdviceSentence> readOnlyList = (IReadOnlyList<AdviceSentence>)ConfigCommon.GetConfig("AdviceSentenceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdviceSentence> list = new List<AdviceSentence>();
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
			AdviceSentence rootAsAdviceSentence = AdviceSentence.GetRootAsAdviceSentence(new ByteBuffer(array));
			list.Add(rootAsAdviceSentence);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdviceSentenceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
