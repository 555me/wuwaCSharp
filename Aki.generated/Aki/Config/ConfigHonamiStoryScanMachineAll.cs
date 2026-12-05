using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryScanMachineAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局内.xlsx";

	private const string TABLE = "HonamiStoryScanMachine";

	private const string COMMAND = "select BinData from `HonamiStoryScanMachine`";

	private const string KEY_PREFIX = "HonamiStoryScanMachineAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryScanMachineAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语局内.xlsx"),
			("表名", "HonamiStoryScanMachine"),
			("语句", "select BinData from `HonamiStoryScanMachine`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryScanMachine`");
	}

	public static IReadOnlyList<HonamiStoryScanMachine>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryScanMachine> readOnlyList = (IReadOnlyList<HonamiStoryScanMachine>)ConfigCommon.GetConfig("HonamiStoryScanMachineAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<HonamiStoryScanMachine> list = new List<HonamiStoryScanMachine>();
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
			HonamiStoryScanMachine rootAsHonamiStoryScanMachine = HonamiStoryScanMachine.GetRootAsHonamiStoryScanMachine(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryScanMachine);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("HonamiStoryScanMachineAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
