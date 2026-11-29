using Aki.Protocol;

public class ChatContentData
{
	public readonly string ContentUniqueId;

	public readonly int SenderPlayerId;

	public int? SenderPlayerIcon;

	public string? SenderPlayerName;

	public readonly string Content;

	public readonly ChatContentType ContentType;

	public readonly ChatChannelNoticeType NoticeType;

	public readonly bool IsOfflineMassage;

	public double TimeStamp;

	public double LastTimeStamp;

	public readonly EChatRoomType ChatRoomType;

	public readonly string? ThirdOnlineId;

	public readonly string? ThirdAvoidId;

	public ChatContentData(string contentUniqueId, int senderPlayerId, string content, ChatContentType contentType, ChatChannelNoticeType noticeType, bool isOfflineMassage, double timeStamp, double lastTimeStamp, EChatRoomType chatRoomType, string? senderPlayerName = null, int? senderPlayerIcon = null, string? thirdOnlineId = null, string? thirdAvoidId = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ContentUniqueId = contentUniqueId;
		SenderPlayerId = senderPlayerId;
		Content = content;
		ContentType = contentType;
		NoticeType = noticeType;
		IsOfflineMassage = isOfflineMassage;
		TimeStamp = timeStamp;
		LastTimeStamp = lastTimeStamp;
		ChatRoomType = chatRoomType;
		SenderPlayerName = senderPlayerName;
		SenderPlayerIcon = senderPlayerIcon;
		ThirdOnlineId = thirdOnlineId;
		ThirdAvoidId = thirdAvoidId;
	}

	public bool IsOwnSend()
	{
		return PlayerInfoModel.Instance.GetId() == SenderPlayerId;
	}
}
