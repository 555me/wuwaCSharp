using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMailToById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mail.db";

	private const string FILE = "y.邮件.xlsx";

	private const string TABLE = "MailTo";

	private const string COMMAND = "select BinData from `MailTo` where Id=?";

	private const string KEY_PREFIX = "MailToById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMailToById()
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
			("表名", "MailTo"),
			("语句", "select BinData from `MailTo` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mail.db", "select BinData from `MailTo` where Id=?");
	}

	public static MailTo? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MailToById"}#{p0Id}");
			if (configBuffer != null)
			{
				return MailTo.GetRootAsMailTo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MailTo rootAsMailTo = MailTo.GetRootAsMailTo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MailToById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMailTo;
	}
}
