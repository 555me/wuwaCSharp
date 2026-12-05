using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAreaTerminalByCountry : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_areaterminal.db";

	private const string FILE = "q.区域终端.xlsx";

	private const string TABLE = "AreaTerminal";

	private const string COMMAND = "select BinData from `AreaTerminal` where Country=?";

	private const string KEY_PREFIX = "AreaTerminalByCountry";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAreaTerminalByCountry()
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
			("语句", "select BinData from `AreaTerminal` where Country=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_areaterminal.db", "select BinData from `AreaTerminal` where Country=?");
	}

	public static IReadOnlyList<AreaTerminal>? GetConfigList(int p0Country, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AreaTerminal> readOnlyList = (IReadOnlyList<AreaTerminal>)ConfigCommon.GetConfig($"{"AreaTerminalByCountry"}#{p0Country}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Country", (object)p0Country));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Country, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"AreaTerminalByCountry"}#{p0Country}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
