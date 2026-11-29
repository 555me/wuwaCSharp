using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdviceWordByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advice.db";

	private const string FILE = "s.溯言.xlsx";

	private const string TABLE = "AdviceWord";

	private const string COMMAND = "select BinData from `AdviceWord` where Type=?";

	private const string KEY_PREFIX = "AdviceWordByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdviceWordByType()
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
			("表名", "AdviceWord"),
			("语句", "select BinData from `AdviceWord` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advice.db", "select BinData from `AdviceWord` where Type=?");
	}

	public static IReadOnlyList<AdviceWord>? GetConfigList(int p0Type, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdviceWord> readOnlyList = (IReadOnlyList<AdviceWord>)ConfigCommon.GetConfig($"{"AdviceWordByType"}#{p0Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AdviceWord> list = new List<AdviceWord>();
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
			AdviceWord rootAsAdviceWord = AdviceWord.GetRootAsAdviceWord(new ByteBuffer(array));
			list.Add(rootAsAdviceWord);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AdviceWordByType"}#{p0Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
