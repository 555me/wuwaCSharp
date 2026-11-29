using Aki.Protocol;

public interface IChatRowSaveInfo
{
	ChatContentType ChatContentType { get; set; }

	string Content { get; set; }

	string MsgId { get; set; }

	bool OfflineMsg { get; set; }

	int SenderUid { get; set; }

	long UtcTime { get; set; }
}
