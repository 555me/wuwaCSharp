using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigActivityLinkageInfoByIdAndLanguage : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitylinkage.db";

	private const string FILE = "h.活动联动页活动.xlsx";

	private const string TABLE = "ActivityLinkageInfo";

	private const string COMMAND = "select BinData from `ActivityLinkageInfo` where ActivityLinkageId=? And Language=?";

	private const string KEY_PREFIX = "ActivityLinkageInfoByIdAndLanguage";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigActivityLinkageInfoByIdAndLanguage()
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
			("表名", "ActivityLinkageInfo"),
			("语句", "select BinData from `ActivityLinkageInfo` where ActivityLinkageId=? And Language=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitylinkage.db", "select BinData from `ActivityLinkageInfo` where ActivityLinkageId=? And Language=?");
	}

	public static ActivityLinkageInfo? GetConfig(int p0ActivityLinkageId, int p1Language, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ActivityLinkageInfoByIdAndLanguage"}#{p0ActivityLinkageId}#{p1Language}");
			if (configBuffer != null)
			{
				return ActivityLinkageInfo.GetRootAsActivityLinkageInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityLinkageId", (object)p0ActivityLinkageId));
		((List<(string, object)>)(object)LogPair).Add(("Language", (object)p1Language));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityLinkageId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Language, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ActivityLinkageInfo rootAsActivityLinkageInfo = ActivityLinkageInfo.GetRootAsActivityLinkageInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ActivityLinkageInfoByIdAndLanguage"}#{p0ActivityLinkageId}#{p1Language}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsActivityLinkageInfo;
	}
}
