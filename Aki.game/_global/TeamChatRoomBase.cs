using System;
using System.Collections.Generic;
using Aki.Protocol;

public class TeamChatRoomBase : ChatRoom
{
	public TeamChatRoomBase(EChatRoomType chatRoomType, int configId)
		: base(chatRoomType, configId)
	{
	}

	public override void AddHistoryChatContent(List<IChatHistory> chatContents)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		EarliestHistoryContentUniqueId = "";
		List<ChatContentData> list = new List<ChatContentData>();
		ChatContentData chatContentData = null;
		foreach (IChatHistory chatContent in chatContents)
		{
			int? senderPlayerId = chatContent.SenderPlayerId;
			string content = chatContent.Content;
			ChatContentType chatContentType = chatContent.ChatContentType;
			Nullable noticeType = chatContent.NoticeType;
			bool isOfflineMassage = true;
			string contentUniqueId = "";
			long? utcTime = chatContent.UtcTime;
			double num = 0.0;
			num = ((!utcTime.HasValue) ? TimeUtil.Instance.GetServerTime() : ((double)utcTime.Value));
			double lastTimeStamp = 0.0;
			if (chatContentData != null)
			{
				lastTimeStamp = chatContentData.TimeStamp;
			}
			string text = null;
			int? num2 = null;
			text = chatContent.SenderPlayerName;
			num2 = chatContent.SenderIcon;
			ChatContentData chatContentData2 = new ChatContentData(contentUniqueId, senderPlayerId.Value, content, chatContentType, noticeType.Value, isOfflineMassage, num, lastTimeStamp, ChatRoomType, text, num2.Value);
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
