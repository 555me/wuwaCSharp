using Aki.Protocol;

public class ChatRowData
{
	public readonly int UniqueId;

	public readonly int SenderPlayerId;

	public int? SenderPlayerIcon;

	public string? SenderPlayerName;

	public readonly int? SenderPlayerNumber;

	public readonly int? TargetPlayerId;

	public readonly string Content = "";

	public readonly ChatContentType ContentType;

	public readonly EChatRoomType ContentChatRoomType;

	public readonly bool IsOfflineMassage;

	public readonly double TimeStamp;

	public bool IsVisible = true;

	public ChatRowData(int uniqueId, int senderPlayerId, string content, ChatContentType contentType, bool isOfflineMassage, EChatRoomType contentChatRoomType, double timeStamp, int? targetPlayerId = null, string? senderPlayerName = null, int? senderPlayerIcon = null, int? senderPlayerNumber = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UniqueId = uniqueId;
		SenderPlayerId = senderPlayerId;
		Content = content;
		ContentType = contentType;
		IsOfflineMassage = isOfflineMassage;
		TargetPlayerId = targetPlayerId;
		ContentChatRoomType = contentChatRoomType;
		TimeStamp = timeStamp;
		SenderPlayerName = senderPlayerName;
		SenderPlayerIcon = senderPlayerIcon;
		SenderPlayerNumber = senderPlayerNumber;
	}
}
