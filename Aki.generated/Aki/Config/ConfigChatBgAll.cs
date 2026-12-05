using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChatBgAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonemsg.db";

	private const string FILE = "s.手机系统.xlsx";

	private const string TABLE = "ChatBg";

	private const string COMMAND = "select BinData from `ChatBg`";

	private const string KEY_PREFIX = "ChatBgAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChatBgAll()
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
			("表名", "ChatBg"),
			("语句", "select BinData from `ChatBg`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonemsg.db", "select BinData from `ChatBg`");
	}

	public static IReadOnlyList<ChatBg>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ChatBg> readOnlyList = (IReadOnlyList<ChatBg>)ConfigCommon.GetConfig("ChatBgAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ChatBg> list = new List<ChatBg>();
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
			ChatBg rootAsChatBg = ChatBg.GetRootAsChatBg(new ByteBuffer(array));
			list.Add(rootAsChatBg);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ChatBgAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
