using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPrefabTextItemByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ui_prefabtextitem.db";

	private const string FILE = "u.UiTextCollect/u.预制体文本收集.csv";

	private const string TABLE = "PrefabTextItem";

	private const string COMMAND = "select BinData from `PrefabTextItem` where ItemId = ?";

	private const string KEY_PREFIX = "PrefabTextItemByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPrefabTextItemByItemId()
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
			("语句", "select BinData from `PrefabTextItem` where ItemId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ui_prefabtextitem.db", "select BinData from `PrefabTextItem` where ItemId = ?");
	}

	public static PrefabTextItem? GetConfig(long p0ItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PrefabTextItemByItemId"}#{p0ItemId}");
			if (configBuffer != null)
			{
				return PrefabTextItem.GetRootAsPrefabTextItem(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemId", (object)p0ItemId));
		if (!ConfigCommon.BindBigInt(HandleId, 1, p0ItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		PrefabTextItem rootAsPrefabTextItem = PrefabTextItem.GetRootAsPrefabTextItem(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PrefabTextItemByItemId"}#{p0ItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPrefabTextItem;
	}
}
