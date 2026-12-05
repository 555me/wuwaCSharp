using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterEcologyStateMachineMappingCsvAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_monsterecologystatemachinemappingcsv.db";

	private const string FILE = "k.可视化编辑/c.Csv/g.怪物生态状态机映射/*.csv*";

	private const string TABLE = "MonsterEcologyStateMachineMappingCsv";

	private const string COMMAND = "select BinData from `MonsterEcologyStateMachineMappingCsv`";

	private const string KEY_PREFIX = "MonsterEcologyStateMachineMappingCsvAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterEcologyStateMachineMappingCsvAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_monsterecologystatemachinemappingcsv.db"),
			("文件", "k.可视化编辑/c.Csv/g.怪物生态状态机映射/*.csv*"),
			("表名", "MonsterEcologyStateMachineMappingCsv"),
			("语句", "select BinData from `MonsterEcologyStateMachineMappingCsv`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_monsterecologystatemachinemappingcsv.db", "select BinData from `MonsterEcologyStateMachineMappingCsv`");
	}

	public static IReadOnlyList<MonsterEcologyStateMachineMappingCsv>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MonsterEcologyStateMachineMappingCsv> readOnlyList = (IReadOnlyList<MonsterEcologyStateMachineMappingCsv>)ConfigCommon.GetConfig("MonsterEcologyStateMachineMappingCsvAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MonsterEcologyStateMachineMappingCsv> list = new List<MonsterEcologyStateMachineMappingCsv>();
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
			MonsterEcologyStateMachineMappingCsv rootAsMonsterEcologyStateMachineMappingCsv = MonsterEcologyStateMachineMappingCsv.GetRootAsMonsterEcologyStateMachineMappingCsv(new ByteBuffer(array));
			list.Add(rootAsMonsterEcologyStateMachineMappingCsv);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MonsterEcologyStateMachineMappingCsvAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
