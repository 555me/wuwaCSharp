using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPrefabTextItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui_prefabtextitem.db";

	private const string FILE = "u.UiTextCollect/u.预制体文本收集.csv";

	private const string TABLE = "PrefabTextItem";

	private const string COMMAND = "select BinData from `PrefabTextItem`";

	private const string KEY_PREFIX = "PrefabTextItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPrefabTextItemAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ui_prefabtextitem.db"),
			("文件", "u.UiTextCollect/u.预制体文本收集.csv"),
			("表名", "PrefabTextItem"),
			("语句", "select BinData from `PrefabTextItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui_prefabtextitem.db", "select BinData from `PrefabTextItem`");
	}

	public static IReadOnlyList<PrefabTextItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PrefabTextItem> readOnlyList = (IReadOnlyList<PrefabTextItem>)ConfigCommon.GetConfig("PrefabTextItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PrefabTextItem> list = new List<PrefabTextItem>();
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
			PrefabTextItem rootAsPrefabTextItem = PrefabTextItem.GetRootAsPrefabTextItem(new ByteBuffer(array));
			list.Add(rootAsPrefabTextItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PrefabTextItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
