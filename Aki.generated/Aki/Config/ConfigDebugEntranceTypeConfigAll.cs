using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDebugEntranceTypeConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_debugview.db";

	private const string FILE = "t.调试界面.xlsx";

	private const string TABLE = "DebugEntranceTypeConfig";

	private const string COMMAND = "select BinData from `DebugEntranceTypeConfig`";

	private const string KEY_PREFIX = "DebugEntranceTypeConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDebugEntranceTypeConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_debugview.db"),
			("文件", "t.调试界面.xlsx"),
			("表名", "DebugEntranceTypeConfig"),
			("语句", "select BinData from `DebugEntranceTypeConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_debugview.db", "select BinData from `DebugEntranceTypeConfig`");
	}

	public static IReadOnlyList<DebugEntranceTypeConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DebugEntranceTypeConfig> readOnlyList = (IReadOnlyList<DebugEntranceTypeConfig>)ConfigCommon.GetConfig("DebugEntranceTypeConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DebugEntranceTypeConfig> list = new List<DebugEntranceTypeConfig>();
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
			DebugEntranceTypeConfig rootAsDebugEntranceTypeConfig = DebugEntranceTypeConfig.GetRootAsDebugEntranceTypeConfig(new ByteBuffer(array));
			list.Add(rootAsDebugEntranceTypeConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DebugEntranceTypeConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
