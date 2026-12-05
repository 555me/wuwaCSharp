using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSlashAndTowerCfgBySeason : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shiptower.db";

	private const string FILE = "g.割草爬塔常驻.xlsx";

	private const string TABLE = "SlashAndTowerCfg";

	private const string COMMAND = "select BinData from `SlashAndTowerCfg` where Season=?";

	private const string KEY_PREFIX = "SlashAndTowerCfgBySeason";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSlashAndTowerCfgBySeason()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_shiptower.db"),
			("文件", "g.割草爬塔常驻.xlsx"),
			("表名", "SlashAndTowerCfg"),
			("语句", "select BinData from `SlashAndTowerCfg` where Season=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shiptower.db", "select BinData from `SlashAndTowerCfg` where Season=?");
	}

	public static IReadOnlyList<SlashAndTowerCfg>? GetConfigList(int p0Season, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SlashAndTowerCfg> readOnlyList = (IReadOnlyList<SlashAndTowerCfg>)ConfigCommon.GetConfig($"{"SlashAndTowerCfgBySeason"}#{p0Season}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Season", (object)p0Season));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Season, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SlashAndTowerCfg> list = new List<SlashAndTowerCfg>();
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
			SlashAndTowerCfg rootAsSlashAndTowerCfg = SlashAndTowerCfg.GetRootAsSlashAndTowerCfg(new ByteBuffer(array));
			list.Add(rootAsSlashAndTowerCfg);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SlashAndTowerCfgBySeason"}#{p0Season}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
