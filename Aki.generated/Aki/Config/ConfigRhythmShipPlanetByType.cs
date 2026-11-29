using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRhythmShipPlanetByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rhythmship.db";

	private const string FILE = "j.节奏飞船_局外.xlsx";

	private const string TABLE = "RhythmShipPlanet";

	private const string COMMAND = "select BinData from `RhythmShipPlanet` where Type=?";

	private const string KEY_PREFIX = "RhythmShipPlanetByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRhythmShipPlanetByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rhythmship.db"),
			("文件", "j.节奏飞船_局外.xlsx"),
			("表名", "RhythmShipPlanet"),
			("语句", "select BinData from `RhythmShipPlanet` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rhythmship.db", "select BinData from `RhythmShipPlanet` where Type=?");
	}

	public static IReadOnlyList<RhythmShipPlanet>? GetConfigList(int p0Type, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RhythmShipPlanet> readOnlyList = (IReadOnlyList<RhythmShipPlanet>)ConfigCommon.GetConfig($"{"RhythmShipPlanetByType"}#{p0Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RhythmShipPlanet> list = new List<RhythmShipPlanet>();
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
			RhythmShipPlanet rootAsRhythmShipPlanet = RhythmShipPlanet.GetRootAsRhythmShipPlanet(new ByteBuffer(array));
			list.Add(rootAsRhythmShipPlanet);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RhythmShipPlanetByType"}#{p0Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
