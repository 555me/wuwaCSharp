using System;
using Aki.Protocol;

public interface IChatHistory
{
	long? UtcTime { get; set; }

	string? MsgId { get; set; }

	int? SenderUid { get; set; }

	int? SenderPlayerId { get; set; }

	string? SenderPlayerName { get; set; }

	int? SenderIcon { get; set; }

	string Content { get; set; }

	ChatContentType ChatContentType { get; set; }

	Nullable NoticeType { get; set; }

	bool? OfflineMsg { get; set; }
}
