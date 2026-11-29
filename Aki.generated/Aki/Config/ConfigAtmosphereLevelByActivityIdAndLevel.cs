using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAtmosphereLevelByActivityIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_spring26.db";

	private const string FILE = "c.3.1春节活动外围.xlsx";

	private const string TABLE = "AtmosphereLevel";

	private const string COMMAND = "select BinData from `AtmosphereLevel` where ActivityId=? AND Level=?";

	private const string KEY_PREFIX = "AtmosphereLevelByActivityIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAtmosphereLevelByActivityIdAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_spring26.db"),
			("文件", "c.3.1春节活动外围.xlsx"),
			("表名", "AtmosphereLevel"),
			("语句", "select BinData from `AtmosphereLevel` where ActivityId=? AND Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_spring26.db", "select BinData from `AtmosphereLevel` where ActivityId=? AND Level=?");
	}

	public static AtmosphereLevel? GetConfig(int p0ActivityId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AtmosphereLevelByActivityIdAndLevel"}#{p0ActivityId}#{p1Level}");
			if (configBuffer != null)
			{
				return AtmosphereLevel.GetRootAsAtmosphereLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AtmosphereLevel rootAsAtmosphereLevel = AtmosphereLevel.GetRootAsAtmosphereLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AtmosphereLevelByActivityIdAndLevel"}#{p0ActivityId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAtmosphereLevel;
	}
}
