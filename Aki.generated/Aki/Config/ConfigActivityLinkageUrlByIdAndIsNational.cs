using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityLinkageUrlByIdAndIsNational : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitylinkage.db";

	private const string FILE = "h.活动联动页活动.xlsx";

	private const string TABLE = "ActivityLinkageUrl";

	private const string COMMAND = "select BinData from `ActivityLinkageUrl` where ActivityLinkageId=? And IsNational=?";

	private const string KEY_PREFIX = "ActivityLinkageUrlByIdAndIsNational";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityLinkageUrlByIdAndIsNational()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activitylinkage.db"),
			("文件", "h.活动联动页活动.xlsx"),
			("表名", "ActivityLinkageUrl"),
			("语句", "select BinData from `ActivityLinkageUrl` where ActivityLinkageId=? And IsNational=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitylinkage.db", "select BinData from `ActivityLinkageUrl` where ActivityLinkageId=? And IsNational=?");
	}

	public static ActivityLinkageUrl? GetConfig(int p0ActivityLinkageId, bool p1IsNational, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ActivityLinkageUrlByIdAndIsNational"}#{p0ActivityLinkageId}#{p1IsNational}");
			if (configBuffer != null)
			{
				return ActivityLinkageUrl.GetRootAsActivityLinkageUrl(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityLinkageId", (object)p0ActivityLinkageId));
		((List<(string, object)>)(object)LogPair).Add(("IsNational", (object)p1IsNational));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityLinkageId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindBool(HandleId, 2, p1IsNational, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ActivityLinkageUrl rootAsActivityLinkageUrl = ActivityLinkageUrl.GetRootAsActivityLinkageUrl(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ActivityLinkageUrlByIdAndIsNational"}#{p0ActivityLinkageId}#{p1IsNational}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsActivityLinkageUrl;
	}
}
