using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuickChatAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_chat.db";

	private const string FILE = "l.聊天.xlsx";

	private const string TABLE = "QuickChat";

	private const string COMMAND = "select BinData from `QuickChat`";

	private const string KEY_PREFIX = "QuickChatAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuickChatAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_chat.db"),
			("文件", "l.聊天.xlsx"),
			("表名", "QuickChat"),
			("语句", "select BinData from `QuickChat`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_chat.db", "select BinData from `QuickChat`");
	}

	public static IReadOnlyList<QuickChat>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QuickChat> readOnlyList = (IReadOnlyList<QuickChat>)ConfigCommon.GetConfig("QuickChatAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QuickChat> list = new List<QuickChat>();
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
			QuickChat rootAsQuickChat = QuickChat.GetRootAsQuickChat(new ByteBuffer(array));
			list.Add(rootAsQuickChat);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QuickChatAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
