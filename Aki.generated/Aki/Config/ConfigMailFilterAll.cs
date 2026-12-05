using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMailFilterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mail.db";

	private const string FILE = "y.邮件.xlsx";

	private const string TABLE = "MailFilter";

	private const string COMMAND = "select BinData from `MailFilter`";

	private const string KEY_PREFIX = "MailFilterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMailFilterAll()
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
			("表名", "MailFilter"),
			("语句", "select BinData from `MailFilter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mail.db", "select BinData from `MailFilter`");
	}

	public static IReadOnlyList<MailFilter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MailFilter> readOnlyList = (IReadOnlyList<MailFilter>)ConfigCommon.GetConfig("MailFilterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MailFilter> list = new List<MailFilter>();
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
			MailFilter rootAsMailFilter = MailFilter.GetRootAsMailFilter(new ByteBuffer(array));
			list.Add(rootAsMailFilter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MailFilterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
