using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSurvivorsWaveByLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_survivors.db";

	private const string FILE = "x.幸存者_关卡.xlsx";

	private const string TABLE = "SurvivorsWave";

	private const string COMMAND = "select BinData from `SurvivorsWave` where Level=?";

	private const string KEY_PREFIX = "SurvivorsWaveByLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSurvivorsWaveByLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_survivors.db"),
			("文件", "x.幸存者_关卡.xlsx"),
			("表名", "SurvivorsWave"),
			("语句", "select BinData from `SurvivorsWave` where Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_survivors.db", "select BinData from `SurvivorsWave` where Level=?");
	}

	public static IReadOnlyList<SurvivorsWave>? GetConfigList(int p0Level, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SurvivorsWave> readOnlyList = (IReadOnlyList<SurvivorsWave>)ConfigCommon.GetConfig($"{"SurvivorsWaveByLevel"}#{p0Level}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SurvivorsWave> list = new List<SurvivorsWave>();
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
			SurvivorsWave rootAsSurvivorsWave = SurvivorsWave.GetRootAsSurvivorsWave(new ByteBuffer(array));
			list.Add(rootAsSurvivorsWave);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SurvivorsWaveByLevel"}#{p0Level}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
