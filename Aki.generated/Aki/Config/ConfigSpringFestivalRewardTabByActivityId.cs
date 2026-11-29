using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpringFestivalRewardTabByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_spring26.db";

	private const string FILE = "c.3.1春节活动外围.xlsx";

	private const string TABLE = "SpringFestivalRewardTab";

	private const string COMMAND = "select BinData from `SpringFestivalRewardTab` where ActivityId=?";

	private const string KEY_PREFIX = "SpringFestivalRewardTabByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpringFestivalRewardTabByActivityId()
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
			("表名", "SpringFestivalRewardTab"),
			("语句", "select BinData from `SpringFestivalRewardTab` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_spring26.db", "select BinData from `SpringFestivalRewardTab` where ActivityId=?");
	}

	public static IReadOnlyList<SpringFestivalRewardTab>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpringFestivalRewardTab> readOnlyList = (IReadOnlyList<SpringFestivalRewardTab>)ConfigCommon.GetConfig($"{"SpringFestivalRewardTabByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SpringFestivalRewardTab> list = new List<SpringFestivalRewardTab>();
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
			SpringFestivalRewardTab rootAsSpringFestivalRewardTab = SpringFestivalRewardTab.GetRootAsSpringFestivalRewardTab(new ByteBuffer(array));
			list.Add(rootAsSpringFestivalRewardTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SpringFestivalRewardTabByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
