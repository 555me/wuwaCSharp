using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPreheatQuestTextAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_preheat.db";

	private const string FILE = "y.预热签到活动.xlsx";

	private const string TABLE = "PreheatQuestText";

	private const string COMMAND = "select BinData from `PreheatQuestText`";

	private const string KEY_PREFIX = "PreheatQuestTextAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPreheatQuestTextAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_preheat.db"),
			("文件", "y.预热签到活动.xlsx"),
			("表名", "PreheatQuestText"),
			("语句", "select BinData from `PreheatQuestText`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_preheat.db", "select BinData from `PreheatQuestText`");
	}

	public static IReadOnlyList<PreheatQuestText>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PreheatQuestText> readOnlyList = (IReadOnlyList<PreheatQuestText>)ConfigCommon.GetConfig("PreheatQuestTextAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PreheatQuestText> list = new List<PreheatQuestText>();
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
			PreheatQuestText rootAsPreheatQuestText = PreheatQuestText.GetRootAsPreheatQuestText(new ByteBuffer(array));
			list.Add(rootAsPreheatQuestText);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PreheatQuestTextAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
