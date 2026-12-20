using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartCompetitorConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dartcompetitorconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/f.飞镖对手/*.csv*";

	private const string TABLE = "DartCompetitorConfig";

	private const string COMMAND = "select BinData from `DartCompetitorConfig`";

	private const string KEY_PREFIX = "DartCompetitorConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartCompetitorConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dartcompetitorconfig.db"),
			("文件", "k.可视化编辑/c.Csv/f.飞镖对手/*.csv*"),
			("表名", "DartCompetitorConfig"),
			("语句", "select BinData from `DartCompetitorConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dartcompetitorconfig.db", "select BinData from `DartCompetitorConfig`");
	}

	public static IReadOnlyList<DartCompetitorConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartCompetitorConfig> readOnlyList = (IReadOnlyList<DartCompetitorConfig>)ConfigCommon.GetConfig("DartCompetitorConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartCompetitorConfig> list = new List<DartCompetitorConfig>();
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
			DartCompetitorConfig rootAsDartCompetitorConfig = DartCompetitorConfig.GetRootAsDartCompetitorConfig(new ByteBuffer(array));
			list.Add(rootAsDartCompetitorConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartCompetitorConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
