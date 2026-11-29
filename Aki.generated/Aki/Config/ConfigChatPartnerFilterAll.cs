using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChatPartnerFilterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonemsg.db";

	private const string FILE = "s.手机系统.xlsx";

	private const string TABLE = "ChatPartnerFilter";

	private const string COMMAND = "select BinData from `ChatPartnerFilter`";

	private const string KEY_PREFIX = "ChatPartnerFilterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChatPartnerFilterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phonemsg.db"),
			("文件", "s.手机系统.xlsx"),
			("表名", "ChatPartnerFilter"),
			("语句", "select BinData from `ChatPartnerFilter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonemsg.db", "select BinData from `ChatPartnerFilter`");
	}

	public static IReadOnlyList<ChatPartnerFilter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ChatPartnerFilter> readOnlyList = (IReadOnlyList<ChatPartnerFilter>)ConfigCommon.GetConfig("ChatPartnerFilterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ChatPartnerFilter> list = new List<ChatPartnerFilter>();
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
			ChatPartnerFilter rootAsChatPartnerFilter = ChatPartnerFilter.GetRootAsChatPartnerFilter(new ByteBuffer(array));
			list.Add(rootAsChatPartnerFilter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ChatPartnerFilterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
