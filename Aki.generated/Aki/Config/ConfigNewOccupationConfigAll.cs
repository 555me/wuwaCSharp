using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewOccupationConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_new_occupation.db";

	private const string FILE = "UniverseEditor/Occupation/无音区玩法占用_Json_Occupation.csv";

	private const string TABLE = "NewOccupationConfig";

	private const string COMMAND = "select BinData from `NewOccupationConfig`";

	private const string KEY_PREFIX = "NewOccupationConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewOccupationConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_new_occupation.db"),
			("文件", "UniverseEditor/Occupation/无音区玩法占用_Json_Occupation.csv"),
			("表名", "NewOccupationConfig"),
			("语句", "select BinData from `NewOccupationConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_new_occupation.db", "select BinData from `NewOccupationConfig`");
	}

	public static IReadOnlyList<NewOccupationConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewOccupationConfig> readOnlyList = (IReadOnlyList<NewOccupationConfig>)ConfigCommon.GetConfig("NewOccupationConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewOccupationConfig> list = new List<NewOccupationConfig>();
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
			NewOccupationConfig rootAsNewOccupationConfig = NewOccupationConfig.GetRootAsNewOccupationConfig(new ByteBuffer(array));
			list.Add(rootAsNewOccupationConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewOccupationConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
