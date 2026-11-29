using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRedNameMonsterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rednamemonster.db";

	private const string FILE = "h.红名战斗.xlsx";

	private const string TABLE = "RedNameMonster";

	private const string COMMAND = "select BinData from `RedNameMonster`";

	private const string KEY_PREFIX = "RedNameMonsterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRedNameMonsterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rednamemonster.db"),
			("文件", "h.红名战斗.xlsx"),
			("表名", "RedNameMonster"),
			("语句", "select BinData from `RedNameMonster`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rednamemonster.db", "select BinData from `RedNameMonster`");
	}

	public static IReadOnlyList<RedNameMonster>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RedNameMonster> readOnlyList = (IReadOnlyList<RedNameMonster>)ConfigCommon.GetConfig("RedNameMonsterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RedNameMonster> list = new List<RedNameMonster>();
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
			RedNameMonster rootAsRedNameMonster = RedNameMonster.GetRootAsRedNameMonster(new ByteBuffer(array));
			list.Add(rootAsRedNameMonster);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RedNameMonsterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
