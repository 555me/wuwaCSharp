using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrapDefenseWaveByTrapDefenseLevelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trapdefense.db";

	private const string FILE = "x.陷阱塔防活动.xlsx";

	private const string TABLE = "TrapDefenseWave";

	private const string COMMAND = "select BinData from `TrapDefenseWave` where TrapDefenseLevelId=?";

	private const string KEY_PREFIX = "TrapDefenseWaveByTrapDefenseLevelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrapDefenseWaveByTrapDefenseLevelId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trapdefense.db"),
			("文件", "x.陷阱塔防活动.xlsx"),
			("表名", "TrapDefenseWave"),
			("语句", "select BinData from `TrapDefenseWave` where TrapDefenseLevelId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trapdefense.db", "select BinData from `TrapDefenseWave` where TrapDefenseLevelId=?");
	}

	public static IReadOnlyList<TrapDefenseWave>? GetConfigList(int p0TrapDefenseLevelId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrapDefenseWave> readOnlyList = (IReadOnlyList<TrapDefenseWave>)ConfigCommon.GetConfig($"{"TrapDefenseWaveByTrapDefenseLevelId"}#{p0TrapDefenseLevelId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TrapDefenseLevelId", (object)p0TrapDefenseLevelId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TrapDefenseLevelId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TrapDefenseWave> list = new List<TrapDefenseWave>();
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
			TrapDefenseWave rootAsTrapDefenseWave = TrapDefenseWave.GetRootAsTrapDefenseWave(new ByteBuffer(array));
			list.Add(rootAsTrapDefenseWave);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TrapDefenseWaveByTrapDefenseLevelId"}#{p0TrapDefenseLevelId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
