using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBuffEquipItemByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_itemattributereward.db";

	private const string FILE = "s.属性奖励.xlsx";

	private const string TABLE = "BuffEquipItem";

	private const string COMMAND = "select BinData from `BuffEquipItem` where ItemId = ?";

	private const string KEY_PREFIX = "BuffEquipItemByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBuffEquipItemByItemId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_itemattributereward.db"),
			("文件", "s.属性奖励.xlsx"),
			("表名", "BuffEquipItem"),
			("语句", "select BinData from `BuffEquipItem` where ItemId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_itemattributereward.db", "select BinData from `BuffEquipItem` where ItemId = ?");
	}

	public static IReadOnlyList<BuffEquipItem>? GetConfigList(int p0ItemId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BuffEquipItem> readOnlyList = (IReadOnlyList<BuffEquipItem>)ConfigCommon.GetConfig($"{"BuffEquipItemByItemId"}#{p0ItemId}");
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
		List<BuffEquipItem> list = new List<BuffEquipItem>();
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
			BuffEquipItem rootAsBuffEquipItem = BuffEquipItem.GetRootAsBuffEquipItem(new ByteBuffer(array));
			list.Add(rootAsBuffEquipItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BuffEquipItemByItemId"}#{p0ItemId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
