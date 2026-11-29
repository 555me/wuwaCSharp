using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDrinksRequireListByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_drinks.db";

	private const string FILE = "t.调饮料.xlsx";

	private const string TABLE = "DrinksRequireList";

	private const string COMMAND = "select BinData from `DrinksRequireList` where RoleId=?";

	private const string KEY_PREFIX = "DrinksRequireListByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDrinksRequireListByRoleId()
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
			("表名", "DrinksRequireList"),
			("语句", "select BinData from `DrinksRequireList` where RoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_drinks.db", "select BinData from `DrinksRequireList` where RoleId=?");
	}

	public static IReadOnlyList<DrinksRequireList>? GetConfigList(int p0RoleId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DrinksRequireList> readOnlyList = (IReadOnlyList<DrinksRequireList>)ConfigCommon.GetConfig($"{"DrinksRequireListByRoleId"}#{p0RoleId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DrinksRequireList> list = new List<DrinksRequireList>();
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
			DrinksRequireList rootAsDrinksRequireList = DrinksRequireList.GetRootAsDrinksRequireList(new ByteBuffer(array));
			list.Add(rootAsDrinksRequireList);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DrinksRequireListByRoleId"}#{p0RoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
