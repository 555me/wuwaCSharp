using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartStrategyConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dartstrategyconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/f.飞镖策略/*.csv*";

	private const string TABLE = "DartStrategyConfig";

	private const string COMMAND = "select BinData from `DartStrategyConfig`";

	private const string KEY_PREFIX = "DartStrategyConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartStrategyConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dartstrategyconfig.db"),
			("文件", "k.可视化编辑/c.Csv/f.飞镖策略/*.csv*"),
			("表名", "DartStrategyConfig"),
			("语句", "select BinData from `DartStrategyConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dartstrategyconfig.db", "select BinData from `DartStrategyConfig`");
	}

	public static IReadOnlyList<DartStrategyConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartStrategyConfig> readOnlyList = (IReadOnlyList<DartStrategyConfig>)ConfigCommon.GetConfig("DartStrategyConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartStrategyConfig> list = new List<DartStrategyConfig>();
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
			DartStrategyConfig rootAsDartStrategyConfig = DartStrategyConfig.GetRootAsDartStrategyConfig(new ByteBuffer(array));
			list.Add(rootAsDartStrategyConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartStrategyConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
