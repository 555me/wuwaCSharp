using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class ChatRoom
{
	public readonly EChatRoomType ChatRoomType;

	protected List<ChatContentData> ChatContentList = new List<ChatContentData>();

	private double CreateTimeStamp = -1.0;

	private bool IsShowRedDot;

	private readonly int ConfigId;

	protected string EarliestHistoryContentUniqueId = "";

	private bool IsOpen;

	public int LocalSaveMsgLimit;

	public int ChatCd;

	public ChatRoom(EChatRoomType chatRoomType, int configId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		ChatRoomType = chatRoomType;
		ConfigId = configId;
		IsOpen = false;
		Nullable chatConfig = ChatConfig.Instance.GetChatConfig(ConfigId);
		if (chatConfig.HasValue)
		{
			Chat value = chatConfig.Value;
			LocalSaveMsgLimit = value.LocalSaveMsgLimit;
			value = chatConfig.Value;
			ChatCd = value.ChatCd;
		}
	}

	public void Reset()
	{
		ChatContentList.Clear();
		CreateTimeStamp = -1.0;
		IsOpen = false;
	}

	public void Open()
	{
		if (!IsOpen)
		{
			CreateTimeStamp = TimeUtil.Instance.GetServerTime();
			IsOpen = true;
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 打开聊天室", new ReadOnlySpan<(string, object)>(("uniqueId", (object)GetUniqueId())));
		}
	}

	public void Close()
	{
		if (IsOpen)
		{
			ChatContentList.Clear();
			CreateTimeStamp = -1.0;
			IsOpen = false;
			Log.Instance.Info((ELogModule)154, (ELogAuthor)5, " 关闭聊天室", new ReadOnlySpan<(string, object)>(("uniqueId", (object)GetUniqueId())));
		}
	}

	public bool GetIsOpen()
	{
		return IsOpen;
	}

	public void SetIsShowRedDot(bool bShow)
	{
		IsShowRedDot = bShow;
	}

	public bool GetIsShowRedDot()
	{
		return IsShowRedDot;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public virtual int GetUniqueId()
	{
		return -1;
	}

	public Nullable GetChatConfig()
	{
		return ChatConfig.Instance.GetChatConfig(ConfigId);
	}

	public IReadOnlyList<ChatContentData> GetChatContentList()
	{
		return ChatContentList;
	}

	public string GetEarliestHistoryContentUniqueId()
	{
		return EarliestHistoryContentUniqueId;
	}

	public double GetCreateTimeStamp()
	{
		return CreateTimeStamp;
	}

	public void ClearCreateTime()
	{
		CreateTimeStamp = -1.0;
	}

	public double GetLastTimeStamp()
	{
		int num = ChatContentList.Count - 1;
		if (num < 0)
		{
			return 0.0;
		}
		return ChatContentList[num].TimeStamp;
	}

	public ChatContentData AddChatContent(string contentUniqueId, int senderPlayerId, string content, ChatContentType contentType, ChatChannelNoticeType noticeType, bool isOfflineMassage, double timeStamp, double lastTimeStamp, string? senderPlayerName = null, int? senderPlayerIcon = null, string? thirdOnlineId = null, string? thirdAvoidId = null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		ChatContentData chatContentData = new ChatContentData(contentUniqueId, senderPlayerId, content, contentType, noticeType, isOfflineMassage, timeStamp, lastTimeStamp, ChatRoomType, senderPlayerName, senderPlayerIcon, thirdOnlineId, thirdAvoidId);
		ChatContentList.Add(chatContentData);
		return chatContentData;
	}

	public ChatContentData? GetLastChatContentData(int lastIndex = 1)
	{
		int num = ChatContentList.Count - lastIndex;
		if (num < 0)
		{
			return null;
		}
		return ChatContentList[num];
	}

	public virtual void AddHistoryChatContent(List<IChatHistory> chatContents)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		chatContents.Sort((IChatHistory a, IChatHistory b) =>
		{
			long? utcTime2 = a.UtcTime;
			long? utcTime3 = b.UtcTime;
			return (int)((!utcTime2.HasValue || !utcTime3.HasValue) ? (a.SenderUid.Value - b.SenderUid.Value) : (utcTime2.Value - utcTime3.Value));
		});
		EarliestHistoryContentUniqueId = chatContents[0].MsgId;
		List<ChatContentData> list = new List<ChatContentData>();
		ChatContentData chatContentData = null;
		foreach (IChatHistory chatContent in chatContents)
		{
			int? senderUid = chatContent.SenderUid;
			string content = chatContent.Content;
			ChatContentType chatContentType = chatContent.ChatContentType;
			bool? offlineMsg = chatContent.OfflineMsg;
			string msgId = chatContent.MsgId;
			long? utcTime = chatContent.UtcTime;
			double num = 0.0;
			num = ((!utcTime.HasValue) ? TimeUtil.Instance.GetServerTime() : ((double)utcTime.Value));
			double lastTimeStamp = 0.0;
			if (chatContentData != null)
			{
				lastTimeStamp = chatContentData.TimeStamp;
			}
			ChatContentData chatContentData2 = new ChatContentData(msgId, senderUid.Value, content, chatContentType, (ChatChannelNoticeType)0, offlineMsg.Value, num, lastTimeStamp, ChatRoomType);
			chatContentData = chatContentData2;
			list.Add(chatContentData2);
		}
		List<ChatContentData> list2 = new List<ChatContentData>();
		foreach (ChatContentData item in list)
		{
			list2.Add(item);
		}
		foreach (ChatContentData chatContent2 in ChatContentList)
		{
			list2.Add(chatContent2);
		}
		ChatContentList = list2;
	}
}
