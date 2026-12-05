using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRefResourceQuestListAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_refresourcequestlist.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/RefResourceQuestList.csv";

	private const string TABLE = "RefResourceQuestList";

	private const string COMMAND = "select BinData from `RefResourceQuestList`";

	private const string KEY_PREFIX = "RefResourceQuestListAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRefResourceQuestListAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_refresourcequestlist.db"),
			("文件", "UniverseEditor/QuestRefMapBlockConfig/RefResourceQuestList.csv"),
			("表名", "RefResourceQuestList"),
			("语句", "select BinData from `RefResourceQuestList`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_refresourcequestlist.db", "select BinData from `RefResourceQuestList`");
	}

	public static IReadOnlyList<RefResourceQuestList>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RefResourceQuestList> readOnlyList = (IReadOnlyList<RefResourceQuestList>)ConfigCommon.GetConfig("RefResourceQuestListAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RefResourceQuestList> list = new List<RefResourceQuestList>();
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
			RefResourceQuestList rootAsRefResourceQuestList = RefResourceQuestList.GetRootAsRefResourceQuestList(new ByteBuffer(array));
			list.Add(rootAsRefResourceQuestList);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RefResourceQuestListAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
