using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchWeeklyChoiceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanchevent.db";

	private const string FILE = "f.弗洛洛牧场_事件.xlsx";

	private const string TABLE = "FloroRanchWeeklyChoice";

	private const string COMMAND = "select BinData from `FloroRanchWeeklyChoice`";

	private const string KEY_PREFIX = "FloroRanchWeeklyChoiceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchWeeklyChoiceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanchevent.db"),
			("文件", "f.弗洛洛牧场_事件.xlsx"),
			("表名", "FloroRanchWeeklyChoice"),
			("语句", "select BinData from `FloroRanchWeeklyChoice`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanchevent.db", "select BinData from `FloroRanchWeeklyChoice`");
	}

	public static IReadOnlyList<FloroRanchWeeklyChoice>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchWeeklyChoice> readOnlyList = (IReadOnlyList<FloroRanchWeeklyChoice>)ConfigCommon.GetConfig("FloroRanchWeeklyChoiceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchWeeklyChoice> list = new List<FloroRanchWeeklyChoice>();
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
			FloroRanchWeeklyChoice rootAsFloroRanchWeeklyChoice = FloroRanchWeeklyChoice.GetRootAsFloroRanchWeeklyChoice(new ByteBuffer(array));
			list.Add(rootAsFloroRanchWeeklyChoice);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchWeeklyChoiceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
