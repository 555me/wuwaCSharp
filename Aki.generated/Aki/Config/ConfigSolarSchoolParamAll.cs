using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolParamAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_主表.xlsx";

	private const string TABLE = "SolarSchoolParam";

	private const string COMMAND = "select BinData from `SolarSchoolParam`";

	private const string KEY_PREFIX = "SolarSchoolParamAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolParamAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_主表.xlsx"),
			("表名", "SolarSchoolParam"),
			("语句", "select BinData from `SolarSchoolParam`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolParam`");
	}

	public static IReadOnlyList<SolarSchoolParam>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolParam> readOnlyList = (IReadOnlyList<SolarSchoolParam>)ConfigCommon.GetConfig("SolarSchoolParamAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SolarSchoolParam> list = new List<SolarSchoolParam>();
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
			SolarSchoolParam rootAsSolarSchoolParam = SolarSchoolParam.GetRootAsSolarSchoolParam(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolParam);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SolarSchoolParamAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
