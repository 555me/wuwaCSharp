using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityRecommendByActivityGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityrecommend.db";

	private const string FILE = "h.活动推荐内容.xlsx";

	private const string TABLE = "ActivityRecommend";

	private const string COMMAND = "select BinData from `ActivityRecommend` where ActivityGroup=?";

	private const string KEY_PREFIX = "ActivityRecommendByActivityGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityRecommendByActivityGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activityrecommend.db"),
			("文件", "h.活动推荐内容.xlsx"),
			("表名", "ActivityRecommend"),
			("语句", "select BinData from `ActivityRecommend` where ActivityGroup=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityrecommend.db", "select BinData from `ActivityRecommend` where ActivityGroup=?");
	}

	public static IReadOnlyList<ActivityRecommend>? GetConfigList(int p0ActivityGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ActivityRecommend> readOnlyList = (IReadOnlyList<ActivityRecommend>)ConfigCommon.GetConfig($"{"ActivityRecommendByActivityGroup"}#{p0ActivityGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityGroup", (object)p0ActivityGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityGroup, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ActivityRecommend> list = new List<ActivityRecommend>();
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
			ActivityRecommend rootAsActivityRecommend = ActivityRecommend.GetRootAsActivityRecommend(new ByteBuffer(array));
			list.Add(rootAsActivityRecommend);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ActivityRecommendByActivityGroup"}#{p0ActivityGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
