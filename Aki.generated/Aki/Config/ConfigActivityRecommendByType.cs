using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityRecommendByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityrecommend.db";

	private const string FILE = "h.活动推荐内容.xlsx";

	private const string TABLE = "ActivityRecommend";

	private const string COMMAND = "select BinData from `ActivityRecommend` where Type=?";

	private const string KEY_PREFIX = "ActivityRecommendByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityRecommendByType()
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
			("语句", "select BinData from `ActivityRecommend` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityrecommend.db", "select BinData from `ActivityRecommend` where Type=?");
	}

	public static ActivityRecommend? GetConfig(int p0Type, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ActivityRecommendByType"}#{p0Type}");
			if (configBuffer != null)
			{
				return ActivityRecommend.GetRootAsActivityRecommend(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ActivityRecommend rootAsActivityRecommend = ActivityRecommend.GetRootAsActivityRecommend(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ActivityRecommendByType"}#{p0Type}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsActivityRecommend;
	}
}
