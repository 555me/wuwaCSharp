using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewTowerScoreLevelByLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newtower.db";

	private const string FILE = "x.3.0新爬塔.xlsx";

	private const string TABLE = "NewTowerScoreLevel";

	private const string COMMAND = "select BinData from `NewTowerScoreLevel` where Level=?";

	private const string KEY_PREFIX = "NewTowerScoreLevelByLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewTowerScoreLevelByLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newtower.db"),
			("文件", "x.3.0新爬塔.xlsx"),
			("表名", "NewTowerScoreLevel"),
			("语句", "select BinData from `NewTowerScoreLevel` where Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newtower.db", "select BinData from `NewTowerScoreLevel` where Level=?");
	}

	public static NewTowerScoreLevel? GetConfig(string p0Level, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("NewTowerScoreLevelByLevel#" + p0Level);
			if (configBuffer != null)
			{
				return NewTowerScoreLevel.GetRootAsNewTowerScoreLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		if (!ConfigCommon.BindString(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		NewTowerScoreLevel rootAsNewTowerScoreLevel = NewTowerScoreLevel.GetRootAsNewTowerScoreLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("NewTowerScoreLevelByLevel#" + p0Level, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsNewTowerScoreLevel;
	}
}
