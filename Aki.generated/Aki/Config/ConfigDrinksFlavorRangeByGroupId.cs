using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDrinksFlavorRangeByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_drinks.db";

	private const string FILE = "t.调饮料.xlsx";

	private const string TABLE = "DrinksFlavorRange";

	private const string COMMAND = "select BinData from `DrinksFlavorRange` where FlavorGroupId=?";

	private const string KEY_PREFIX = "DrinksFlavorRangeByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDrinksFlavorRangeByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_drinks.db"),
			("文件", "t.调饮料.xlsx"),
			("表名", "DrinksFlavorRange"),
			("语句", "select BinData from `DrinksFlavorRange` where FlavorGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_drinks.db", "select BinData from `DrinksFlavorRange` where FlavorGroupId=?");
	}

	public static IReadOnlyList<DrinksFlavorRange>? GetConfigList(int p0FlavorGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DrinksFlavorRange> readOnlyList = (IReadOnlyList<DrinksFlavorRange>)ConfigCommon.GetConfig($"{"DrinksFlavorRangeByGroupId"}#{p0FlavorGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FlavorGroupId", (object)p0FlavorGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FlavorGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DrinksFlavorRange> list = new List<DrinksFlavorRange>();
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
			DrinksFlavorRange rootAsDrinksFlavorRange = DrinksFlavorRange.GetRootAsDrinksFlavorRange(new ByteBuffer(array));
			list.Add(rootAsDrinksFlavorRange);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DrinksFlavorRangeByGroupId"}#{p0FlavorGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
