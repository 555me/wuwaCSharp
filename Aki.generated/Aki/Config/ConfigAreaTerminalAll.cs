using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAreaTerminalAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_areaterminal.db";

	private const string FILE = "q.区域终端.xlsx";

	private const string TABLE = "AreaTerminal";

	private const string COMMAND = "select BinData from `AreaTerminal`";

	private const string KEY_PREFIX = "AreaTerminalAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAreaTerminalAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_areaterminal.db"),
			("文件", "q.区域终端.xlsx"),
			("表名", "AreaTerminal"),
			("语句", "select BinData from `AreaTerminal`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_areaterminal.db", "select BinData from `AreaTerminal`");
	}

	public static IReadOnlyList<AreaTerminal>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AreaTerminal> readOnlyList = (IReadOnlyList<AreaTerminal>)ConfigCommon.GetConfig("AreaTerminalAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AreaTerminal> list = new List<AreaTerminal>();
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
			AreaTerminal rootAsAreaTerminal = AreaTerminal.GetRootAsAreaTerminal(new ByteBuffer(array));
			list.Add(rootAsAreaTerminal);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AreaTerminalAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
