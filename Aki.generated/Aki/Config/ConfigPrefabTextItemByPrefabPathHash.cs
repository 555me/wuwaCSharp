using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPrefabTextItemByPrefabPathHash : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui_prefabtextitem.db";

	private const string FILE = "u.UiTextCollect/u.预制体文本收集.csv";

	private const string TABLE = "PrefabTextItem";

	private const string COMMAND = "select BinData from `PrefabTextItem` where PrefabPathHash = ?";

	private const string KEY_PREFIX = "PrefabTextItemByPrefabPathHash";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPrefabTextItemByPrefabPathHash()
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
			("语句", "select BinData from `PrefabTextItem` where PrefabPathHash = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui_prefabtextitem.db", "select BinData from `PrefabTextItem` where PrefabPathHash = ?");
	}

	public static IReadOnlyList<PrefabTextItem>? GetConfigList(long p0PrefabPathHash, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PrefabTextItem> readOnlyList = (IReadOnlyList<PrefabTextItem>)ConfigCommon.GetConfig($"{"PrefabTextItemByPrefabPathHash"}#{p0PrefabPathHash}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PrefabPathHash", (object)p0PrefabPathHash));
		if (!ConfigCommon.BindBigInt(HandleId, 1, p0PrefabPathHash, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"PrefabTextItemByPrefabPathHash"}#{p0PrefabPathHash}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
