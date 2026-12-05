using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolEventCheckOptByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_玩法.xlsx";

	private const string TABLE = "SolarSchoolEventCheckOpt";

	private const string COMMAND = "select BinData from `SolarSchoolEventCheckOpt` where GroupId=?";

	private const string KEY_PREFIX = "SolarSchoolEventCheckOptByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolEventCheckOptByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_玩法.xlsx"),
			("表名", "SolarSchoolEventCheckOpt"),
			("语句", "select BinData from `SolarSchoolEventCheckOpt` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolEventCheckOpt` where GroupId=?");
	}

	public static IReadOnlyList<SolarSchoolEventCheckOpt>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SolarSchoolEventCheckOpt> readOnlyList = (IReadOnlyList<SolarSchoolEventCheckOpt>)ConfigCommon.GetConfig($"{"SolarSchoolEventCheckOptByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SolarSchoolEventCheckOpt> list = new List<SolarSchoolEventCheckOpt>();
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
			SolarSchoolEventCheckOpt rootAsSolarSchoolEventCheckOpt = SolarSchoolEventCheckOpt.GetRootAsSolarSchoolEventCheckOpt(new ByteBuffer(array));
			list.Add(rootAsSolarSchoolEventCheckOpt);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SolarSchoolEventCheckOptByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
