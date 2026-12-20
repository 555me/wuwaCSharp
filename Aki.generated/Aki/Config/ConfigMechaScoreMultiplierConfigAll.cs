using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaScoreMultiplierConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechascoreconfig.db";

	private const string FILE = "j.机甲赛道计分配置.xlsx";

	private const string TABLE = "MechaScoreMultiplierConfig";

	private const string COMMAND = "select BinData from `MechaScoreMultiplierConfig`";

	private const string KEY_PREFIX = "MechaScoreMultiplierConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaScoreMultiplierConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechascoreconfig.db"),
			("文件", "j.机甲赛道计分配置.xlsx"),
			("表名", "MechaScoreMultiplierConfig"),
			("语句", "select BinData from `MechaScoreMultiplierConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechascoreconfig.db", "select BinData from `MechaScoreMultiplierConfig`");
	}

	public static IReadOnlyList<MechaScoreMultiplierConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaScoreMultiplierConfig> readOnlyList = (IReadOnlyList<MechaScoreMultiplierConfig>)ConfigCommon.GetConfig("MechaScoreMultiplierConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaScoreMultiplierConfig> list = new List<MechaScoreMultiplierConfig>();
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
			MechaScoreMultiplierConfig rootAsMechaScoreMultiplierConfig = MechaScoreMultiplierConfig.GetRootAsMechaScoreMultiplierConfig(new ByteBuffer(array));
			list.Add(rootAsMechaScoreMultiplierConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaScoreMultiplierConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
