using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRedNameMonsterActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rednamemonster.db";

	private const string FILE = "h.红名战斗.xlsx";

	private const string TABLE = "RedNameMonsterActivity";

	private const string COMMAND = "select BinData from `RedNameMonsterActivity`";

	private const string KEY_PREFIX = "RedNameMonsterActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRedNameMonsterActivityAll()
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
			("表名", "RedNameMonsterActivity"),
			("语句", "select BinData from `RedNameMonsterActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rednamemonster.db", "select BinData from `RedNameMonsterActivity`");
	}

	public static IReadOnlyList<RedNameMonsterActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RedNameMonsterActivity> readOnlyList = (IReadOnlyList<RedNameMonsterActivity>)ConfigCommon.GetConfig("RedNameMonsterActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RedNameMonsterActivity> list = new List<RedNameMonsterActivity>();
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
			RedNameMonsterActivity rootAsRedNameMonsterActivity = RedNameMonsterActivity.GetRootAsRedNameMonsterActivity(new ByteBuffer(array));
			list.Add(rootAsRedNameMonsterActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RedNameMonsterActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
