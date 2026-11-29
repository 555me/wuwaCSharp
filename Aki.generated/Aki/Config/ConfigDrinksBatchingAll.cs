using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDrinksBatchingAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_drinks.db";

	private const string FILE = "t.调饮料.xlsx";

	private const string TABLE = "DrinksBatching";

	private const string COMMAND = "select BinData from `DrinksBatching`";

	private const string KEY_PREFIX = "DrinksBatchingAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDrinksBatchingAll()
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
			("表名", "DrinksBatching"),
			("语句", "select BinData from `DrinksBatching`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_drinks.db", "select BinData from `DrinksBatching`");
	}

	public static IReadOnlyList<DrinksBatching>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DrinksBatching> readOnlyList = (IReadOnlyList<DrinksBatching>)ConfigCommon.GetConfig("DrinksBatchingAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DrinksBatching> list = new List<DrinksBatching>();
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
			DrinksBatching rootAsDrinksBatching = DrinksBatching.GetRootAsDrinksBatching(new ByteBuffer(array));
			list.Add(rootAsDrinksBatching);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DrinksBatchingAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
