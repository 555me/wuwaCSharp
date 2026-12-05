using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolInfluenceLevelByInfluenceTypeAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_任务.xlsx";

	private const string TABLE = "SolarSchoolInfluenceLevel";

	private const string COMMAND = "select BinData from `SolarSchoolInfluenceLevel` where InfluenceType=? AND Level=?";

	private const string KEY_PREFIX = "SolarSchoolInfluenceLevelByInfluenceTypeAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolInfluenceLevelByInfluenceTypeAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_任务.xlsx"),
			("表名", "SolarSchoolInfluenceLevel"),
			("语句", "select BinData from `SolarSchoolInfluenceLevel` where InfluenceType=? AND Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolInfluenceLevel` where InfluenceType=? AND Level=?");
	}

	public static SolarSchoolInfluenceLevel? GetConfig(int p0InfluenceType, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SolarSchoolInfluenceLevelByInfluenceTypeAndLevel"}#{p0InfluenceType}#{p1Level}");
			if (configBuffer != null)
			{
				return SolarSchoolInfluenceLevel.GetRootAsSolarSchoolInfluenceLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InfluenceType", (object)p0InfluenceType));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InfluenceType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SolarSchoolInfluenceLevel rootAsSolarSchoolInfluenceLevel = SolarSchoolInfluenceLevel.GetRootAsSolarSchoolInfluenceLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SolarSchoolInfluenceLevelByInfluenceTypeAndLevel"}#{p0InfluenceType}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSolarSchoolInfluenceLevel;
	}
}
