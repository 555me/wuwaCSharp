using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRedNameBossAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rednamemonster.db";

	private const string FILE = "h.红名战斗.xlsx";

	private const string TABLE = "RedNameBoss";

	private const string COMMAND = "select BinData from `RedNameBoss`";

	private const string KEY_PREFIX = "RedNameBossAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRedNameBossAll()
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
			("表名", "RedNameBoss"),
			("语句", "select BinData from `RedNameBoss`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rednamemonster.db", "select BinData from `RedNameBoss`");
	}

	public static IReadOnlyList<RedNameBoss>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RedNameBoss> readOnlyList = (IReadOnlyList<RedNameBoss>)ConfigCommon.GetConfig("RedNameBossAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RedNameBoss> list = new List<RedNameBoss>();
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
			RedNameBoss rootAsRedNameBoss = RedNameBoss.GetRootAsRedNameBoss(new ByteBuffer(array));
			list.Add(rootAsRedNameBoss);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RedNameBossAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
