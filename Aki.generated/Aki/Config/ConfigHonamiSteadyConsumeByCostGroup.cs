using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiSteadyConsumeByCostGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局内.xlsx";

	private const string TABLE = "HonamiSteadyConsume";

	private const string COMMAND = "select BinData from `HonamiSteadyConsume` where CostGroup = ?";

	private const string KEY_PREFIX = "HonamiSteadyConsumeByCostGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiSteadyConsumeByCostGroup()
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
			("表名", "HonamiSteadyConsume"),
			("语句", "select BinData from `HonamiSteadyConsume` where CostGroup = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiSteadyConsume` where CostGroup = ?");
	}

	public static IReadOnlyList<HonamiSteadyConsume>? GetConfigList(int p0CostGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiSteadyConsume> readOnlyList = (IReadOnlyList<HonamiSteadyConsume>)ConfigCommon.GetConfig($"{"HonamiSteadyConsumeByCostGroup"}#{p0CostGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CostGroup", (object)p0CostGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CostGroup, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<HonamiSteadyConsume> list = new List<HonamiSteadyConsume>();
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
			HonamiSteadyConsume rootAsHonamiSteadyConsume = HonamiSteadyConsume.GetRootAsHonamiSteadyConsume(new ByteBuffer(array));
			list.Add(rootAsHonamiSteadyConsume);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HonamiSteadyConsumeByCostGroup"}#{p0CostGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
