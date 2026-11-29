using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterHandBookAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook.db";

	private const string FILE = "t.图鉴系统.xlsx";

	private const string TABLE = "MonsterHandBook";

	private const string COMMAND = "select BinData from `MonsterHandBook`";

	private const string KEY_PREFIX = "MonsterHandBookAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterHandBookAll()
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
			("表名", "MonsterHandBook"),
			("语句", "select BinData from `MonsterHandBook`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook.db", "select BinData from `MonsterHandBook`");
	}

	public static IReadOnlyList<MonsterHandBook>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MonsterHandBook> readOnlyList = (IReadOnlyList<MonsterHandBook>)ConfigCommon.GetConfig("MonsterHandBookAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MonsterHandBook> list = new List<MonsterHandBook>();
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
			MonsterHandBook rootAsMonsterHandBook = MonsterHandBook.GetRootAsMonsterHandBook(new ByteBuffer(array));
			list.Add(rootAsMonsterHandBook);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MonsterHandBookAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
