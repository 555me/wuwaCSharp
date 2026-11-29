using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMailByMailId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mail.db";

	private const string FILE = "y.邮件.xlsx";

	private const string TABLE = "Mail";

	private const string COMMAND = "select BinData from `Mail` where MailId=?";

	private const string KEY_PREFIX = "MailByMailId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMailByMailId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mail.db"),
			("文件", "y.邮件.xlsx"),
			("表名", "Mail"),
			("语句", "select BinData from `Mail` where MailId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mail.db", "select BinData from `Mail` where MailId=?");
	}

	public static Mail? GetConfig(int p0MailId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MailByMailId"}#{p0MailId}");
			if (configBuffer != null)
			{
				return Mail.GetRootAsMail(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MailId", (object)p0MailId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MailId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Mail rootAsMail = Mail.GetRootAsMail(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MailByMailId"}#{p0MailId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMail;
	}
}
