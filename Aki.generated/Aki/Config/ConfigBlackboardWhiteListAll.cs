using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBlackboardWhiteListAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ai.db";

	private const string FILE = "a.AI黑板同步白名单.xlsx";

	private const string TABLE = "BlackboardWhiteList";

	private const string COMMAND = "select BinData from `BlackboardWhiteList`";

	private const string KEY_PREFIX = "BlackboardWhiteListAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBlackboardWhiteListAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ai.db"),
			("文件", "a.AI黑板同步白名单.xlsx"),
			("表名", "BlackboardWhiteList"),
			("语句", "select BinData from `BlackboardWhiteList`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ai.db", "select BinData from `BlackboardWhiteList`");
	}

	public static IReadOnlyList<BlackboardWhiteList>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BlackboardWhiteList> readOnlyList = (IReadOnlyList<BlackboardWhiteList>)ConfigCommon.GetConfig("BlackboardWhiteListAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BlackboardWhiteList> list = new List<BlackboardWhiteList>();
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
			BlackboardWhiteList rootAsBlackboardWhiteList = BlackboardWhiteList.GetRootAsBlackboardWhiteList(new ByteBuffer(array));
			list.Add(rootAsBlackboardWhiteList);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BlackboardWhiteListAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
