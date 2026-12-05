using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewOccupationConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_new_occupation.db";

	private const string FILE = "UniverseEditor/Occupation/无音区玩法占用_Json_Occupation.csv";

	private const string TABLE = "NewOccupationConfig";

	private const string COMMAND = "select BinData from `NewOccupationConfig` where Id=?";

	private const string KEY_PREFIX = "NewOccupationConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewOccupationConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_new_occupation.db"),
			("文件", "UniverseEditor/Occupation/无音区玩法占用_Json_Occupation.csv"),
			("表名", "NewOccupationConfig"),
			("语句", "select BinData from `NewOccupationConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_new_occupation.db", "select BinData from `NewOccupationConfig` where Id=?");
	}

	public static NewOccupationConfig? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("NewOccupationConfigById#" + p0Id);
			if (configBuffer != null)
			{
				return NewOccupationConfig.GetRootAsNewOccupationConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		NewOccupationConfig rootAsNewOccupationConfig = NewOccupationConfig.GetRootAsNewOccupationConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("NewOccupationConfigById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsNewOccupationConfig;
	}
}
