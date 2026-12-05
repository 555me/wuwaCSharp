using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSlashTowerShowStageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shiptower.db";

	private const string FILE = "g.割草爬塔常驻.xlsx";

	private const string TABLE = "SlashTowerShowStage";

	private const string COMMAND = "select BinData from `SlashTowerShowStage`";

	private const string KEY_PREFIX = "SlashTowerShowStageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSlashTowerShowStageAll()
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
			("表名", "SlashTowerShowStage"),
			("语句", "select BinData from `SlashTowerShowStage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shiptower.db", "select BinData from `SlashTowerShowStage`");
	}

	public static IReadOnlyList<SlashTowerShowStage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SlashTowerShowStage> readOnlyList = (IReadOnlyList<SlashTowerShowStage>)ConfigCommon.GetConfig("SlashTowerShowStageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SlashTowerShowStage> list = new List<SlashTowerShowStage>();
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
			SlashTowerShowStage rootAsSlashTowerShowStage = SlashTowerShowStage.GetRootAsSlashTowerShowStage(new ByteBuffer(array));
			list.Add(rootAsSlashTowerShowStage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SlashTowerShowStageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
