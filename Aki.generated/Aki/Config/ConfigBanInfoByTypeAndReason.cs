using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBanInfoByTypeAndReason : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_report.db";

	private const string FILE = "f.封禁处罚.xlsx";

	private const string TABLE = "BanInfo";

	private const string COMMAND = "select BinData from `BanInfo` where BanType=? AND BanReason=?";

	private const string KEY_PREFIX = "BanInfoByTypeAndReason";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBanInfoByTypeAndReason()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_report.db"),
			("文件", "f.封禁处罚.xlsx"),
			("表名", "BanInfo"),
			("语句", "select BinData from `BanInfo` where BanType=? AND BanReason=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_report.db", "select BinData from `BanInfo` where BanType=? AND BanReason=?");
	}

	public static BanInfo? GetConfig(int p0BanType, int p1BanReason, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BanInfoByTypeAndReason"}#{p0BanType}#{p1BanReason}");
			if (configBuffer != null)
			{
				return BanInfo.GetRootAsBanInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BanType", (object)p0BanType));
		((List<(string, object)>)(object)LogPair).Add(("BanReason", (object)p1BanReason));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BanType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1BanReason, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BanInfo rootAsBanInfo = BanInfo.GetRootAsBanInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BanInfoByTypeAndReason"}#{p0BanType}#{p1BanReason}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBanInfo;
	}
}
