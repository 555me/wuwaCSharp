using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChatExpressionByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_chat.db";

	private const string FILE = "l.聊天.xlsx";

	private const string TABLE = "ChatExpression";

	private const string COMMAND = "select BinData from `ChatExpression` where GroupId=?";

	private const string KEY_PREFIX = "ChatExpressionByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChatExpressionByGroupId()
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
			("表名", "ChatExpression"),
			("语句", "select BinData from `ChatExpression` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_chat.db", "select BinData from `ChatExpression` where GroupId=?");
	}

	public static IReadOnlyList<ChatExpression>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ChatExpression> readOnlyList = (IReadOnlyList<ChatExpression>)ConfigCommon.GetConfig($"{"ChatExpressionByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ChatExpression> list = new List<ChatExpression>();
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
			ChatExpression rootAsChatExpression = ChatExpression.GetRootAsChatExpression(new ByteBuffer(array));
			list.Add(rootAsChatExpression);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ChatExpressionByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
