using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchTaskTabAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanch.db";

	private const string FILE = "f.弗洛洛牧场.xlsx";

	private const string TABLE = "FloroRanchTaskTab";

	private const string COMMAND = "select BinData from `FloroRanchTaskTab`";

	private const string KEY_PREFIX = "FloroRanchTaskTabAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchTaskTabAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanch.db"),
			("文件", "f.弗洛洛牧场.xlsx"),
			("表名", "FloroRanchTaskTab"),
			("语句", "select BinData from `FloroRanchTaskTab`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanch.db", "select BinData from `FloroRanchTaskTab`");
	}

	public static IReadOnlyList<FloroRanchTaskTab>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchTaskTab> readOnlyList = (IReadOnlyList<FloroRanchTaskTab>)ConfigCommon.GetConfig("FloroRanchTaskTabAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchTaskTab> list = new List<FloroRanchTaskTab>();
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
			FloroRanchTaskTab rootAsFloroRanchTaskTab = FloroRanchTaskTab.GetRootAsFloroRanchTaskTab(new ByteBuffer(array));
			list.Add(rootAsFloroRanchTaskTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchTaskTabAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
