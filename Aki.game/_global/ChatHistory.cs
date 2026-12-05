using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public class ChatHistory : IChatHistory
{
	public long? UtcTime { get; set; }

	public string? MsgId { get; set; }

	public int? SenderUid { get; set; }

	public int? SenderPlayerId { get; set; }

	public string? SenderPlayerName { get; set; }

	public int? SenderIcon { get; set; }

	public string Content { get; set; }

	public ChatContentType ChatContentType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Nullable NoticeType { get; set; }

	public bool? OfflineMsg { get; set; }
}
