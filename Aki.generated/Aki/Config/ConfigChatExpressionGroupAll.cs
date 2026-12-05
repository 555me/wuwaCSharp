using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChatExpressionGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_chat.db";

	private const string FILE = "l.聊天.xlsx";

	private const string TABLE = "ChatExpressionGroup";

	private const string COMMAND = "select BinData from `ChatExpressionGroup`";

	private const string KEY_PREFIX = "ChatExpressionGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChatExpressionGroupAll()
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
			("表名", "ChatExpressionGroup"),
			("语句", "select BinData from `ChatExpressionGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_chat.db", "select BinData from `ChatExpressionGroup`");
	}

	public static IReadOnlyList<ChatExpressionGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ChatExpressionGroup> readOnlyList = (IReadOnlyList<ChatExpressionGroup>)ConfigCommon.GetConfig("ChatExpressionGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ChatExpressionGroup> list = new List<ChatExpressionGroup>();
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
			ChatExpressionGroup rootAsChatExpressionGroup = ChatExpressionGroup.GetRootAsChatExpressionGroup(new ByteBuffer(array));
			list.Add(rootAsChatExpressionGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ChatExpressionGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
