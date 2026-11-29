using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestResourceWhiteAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "QuestResourceWhite";

	private const string COMMAND = "select BinData from `QuestResourceWhite`";

	private const string KEY_PREFIX = "QuestResourceWhiteAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestResourceWhiteAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "QuestResourceWhite"),
			("语句", "select BinData from `QuestResourceWhite`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `QuestResourceWhite`");
	}

	public static IReadOnlyList<QuestResourceWhite>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuestResourceWhite> readOnlyList = (IReadOnlyList<QuestResourceWhite>)ConfigCommon.GetConfig("QuestResourceWhiteAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuestResourceWhite> list = new List<QuestResourceWhite>();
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
			QuestResourceWhite rootAsQuestResourceWhite = QuestResourceWhite.GetRootAsQuestResourceWhite(new ByteBuffer(array));
			list.Add(rootAsQuestResourceWhite);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuestResourceWhiteAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
