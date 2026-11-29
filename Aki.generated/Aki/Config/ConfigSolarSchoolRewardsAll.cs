using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolRewardsAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_投放.xlsx";

	private const string TABLE = "SolarSchoolRewards";

	private const string COMMAND = "select BinData from `SolarSchoolRewards`";

	private const string KEY_PREFIX = "SolarSchoolRewardsAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolRewardsAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_投放.xlsx"),
			("表名", "SolarSchoolRewards"),
			("语句", "select BinData from `SolarSchoolRewards`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolRewards`");
	}

	public static IReadOnlyList<SolarSchoolRewards>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolRewards> readOnlyList = (IReadOnlyList<SolarSchoolRewards>)ConfigCommon.GetConfig("SolarSchoolRewardsAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SolarSchoolRewards> list = new List<SolarSchoolRewards>();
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
			SolarSchoolRewards rootAsSolarSchoolRewards = SolarSchoolRewards.GetRootAsSolarSchoolRewards(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolRewards);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SolarSchoolRewardsAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
