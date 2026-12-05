using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigItemHandBookTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook.db";

	private const string FILE = "t.图鉴系统.xlsx";

	private const string TABLE = "ItemHandBookType";

	private const string COMMAND = "select BinData from `ItemHandBookType`";

	private const string KEY_PREFIX = "ItemHandBookTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigItemHandBookTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_handbook.db"),
			("文件", "t.图鉴系统.xlsx"),
			("表名", "ItemHandBookType"),
			("语句", "select BinData from `ItemHandBookType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook.db", "select BinData from `ItemHandBookType`");
	}

	public static IReadOnlyList<ItemHandBookType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ItemHandBookType> readOnlyList = (IReadOnlyList<ItemHandBookType>)ConfigCommon.GetConfig("ItemHandBookTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ItemHandBookType> list = new List<ItemHandBookType>();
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
			ItemHandBookType rootAsItemHandBookType = ItemHandBookType.GetRootAsItemHandBookType(new ByteBuffer(array));
			list.Add(rootAsItemHandBookType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ItemHandBookTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
