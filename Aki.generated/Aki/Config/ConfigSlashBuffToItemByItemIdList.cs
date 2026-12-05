using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSlashBuffToItemByItemIdList : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shiptower.db";

	private const string FILE = "g.割草爬塔常驻.xlsx";

	private const string TABLE = "SlashBuffToItem";

	private const string COMMAND = "select BinData from `SlashBuffToItem` where ItemId=?";

	private const string KEY_PREFIX = "SlashBuffToItemByItemIdList";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSlashBuffToItemByItemIdList()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_shiptower.db"),
			("文件", "g.割草爬塔常驻.xlsx"),
			("表名", "SlashBuffToItem"),
			("语句", "select BinData from `SlashBuffToItem` where ItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shiptower.db", "select BinData from `SlashBuffToItem` where ItemId=?");
	}

	public static IReadOnlyList<SlashBuffToItem>? GetConfigList(int p0ItemId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SlashBuffToItem> readOnlyList = (IReadOnlyList<SlashBuffToItem>)ConfigCommon.GetConfig($"{"SlashBuffToItemByItemIdList"}#{p0ItemId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemId", (object)p0ItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ItemId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SlashBuffToItem> list = new List<SlashBuffToItem>();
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
			SlashBuffToItem rootAsSlashBuffToItem = SlashBuffToItem.GetRootAsSlashBuffToItem(new ByteBuffer(array));
			list.Add(rootAsSlashBuffToItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SlashBuffToItemByItemIdList"}#{p0ItemId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
