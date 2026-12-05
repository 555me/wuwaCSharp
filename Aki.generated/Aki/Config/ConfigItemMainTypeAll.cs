using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigItemMainTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bag.db";

	private const string FILE = "b.背包.xlsx";

	private const string TABLE = "ItemMainType";

	private const string COMMAND = "select BinData from `ItemMainType`";

	private const string KEY_PREFIX = "ItemMainTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigItemMainTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_bag.db"),
			("文件", "b.背包.xlsx"),
			("表名", "ItemMainType"),
			("语句", "select BinData from `ItemMainType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bag.db", "select BinData from `ItemMainType`");
	}

	public static IReadOnlyList<ItemMainType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ItemMainType> readOnlyList = (IReadOnlyList<ItemMainType>)ConfigCommon.GetConfig("ItemMainTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ItemMainType> list = new List<ItemMainType>();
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
			ItemMainType rootAsItemMainType = ItemMainType.GetRootAsItemMainType(new ByteBuffer(array));
			list.Add(rootAsItemMainType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ItemMainTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
