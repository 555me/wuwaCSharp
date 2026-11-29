using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRecallRouletteFuncAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questrecall.db";

	private const string FILE = "r.任务回顾.xlsx";

	private const string TABLE = "RecallRouletteFunc";

	private const string COMMAND = "select BinData from `RecallRouletteFunc`";

	private const string KEY_PREFIX = "RecallRouletteFuncAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRecallRouletteFuncAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questrecall.db"),
			("文件", "r.任务回顾.xlsx"),
			("表名", "RecallRouletteFunc"),
			("语句", "select BinData from `RecallRouletteFunc`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questrecall.db", "select BinData from `RecallRouletteFunc`");
	}

	public static IReadOnlyList<RecallRouletteFunc>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RecallRouletteFunc> readOnlyList = (IReadOnlyList<RecallRouletteFunc>)ConfigCommon.GetConfig("RecallRouletteFuncAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RecallRouletteFunc> list = new List<RecallRouletteFunc>();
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
			RecallRouletteFunc rootAsRecallRouletteFunc = RecallRouletteFunc.GetRootAsRecallRouletteFunc(new ByteBuffer(array));
			list.Add(rootAsRecallRouletteFunc);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RecallRouletteFuncAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
