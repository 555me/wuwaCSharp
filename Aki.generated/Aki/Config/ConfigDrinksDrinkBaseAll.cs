using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDrinksDrinkBaseAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_drinks.db";

	private const string FILE = "t.调饮料.xlsx";

	private const string TABLE = "DrinksDrinkBase";

	private const string COMMAND = "select BinData from `DrinksDrinkBase`";

	private const string KEY_PREFIX = "DrinksDrinkBaseAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDrinksDrinkBaseAll()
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
			("表名", "DrinksDrinkBase"),
			("语句", "select BinData from `DrinksDrinkBase`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_drinks.db", "select BinData from `DrinksDrinkBase`");
	}

	public static IReadOnlyList<DrinksDrinkBase>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DrinksDrinkBase> readOnlyList = (IReadOnlyList<DrinksDrinkBase>)ConfigCommon.GetConfig("DrinksDrinkBaseAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DrinksDrinkBase> list = new List<DrinksDrinkBase>();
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
			DrinksDrinkBase rootAsDrinksDrinkBase = DrinksDrinkBase.GetRootAsDrinksDrinkBase(new ByteBuffer(array));
			list.Add(rootAsDrinksDrinkBase);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DrinksDrinkBaseAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
