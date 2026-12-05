using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisSettingByKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetris.db";

	private const string FILE = "e.俄罗斯方块.xlsx";

	private const string TABLE = "TetrisSetting";

	private const string COMMAND = "select BinData from `TetrisSetting` where Key=?";

	private const string KEY_PREFIX = "TetrisSettingByKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisSettingByKey()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tetris.db"),
			("文件", "e.俄罗斯方块.xlsx"),
			("表名", "TetrisSetting"),
			("语句", "select BinData from `TetrisSetting` where Key=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetris.db", "select BinData from `TetrisSetting` where Key=?");
	}

	public static TetrisSetting? GetConfig(string p0Key, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("TetrisSettingByKey#" + p0Key);
			if (configBuffer != null)
			{
				return TetrisSetting.GetRootAsTetrisSetting(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Key", (object)p0Key));
		if (!ConfigCommon.BindString(HandleId, 1, p0Key, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TetrisSetting rootAsTetrisSetting = TetrisSetting.GetRootAsTetrisSetting(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("TetrisSettingByKey#" + p0Key, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTetrisSetting;
	}
}
