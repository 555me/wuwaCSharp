using System.Runtime.CompilerServices;
using Aki.Protocol;

public class ChatRowSaveInfo : IChatRowSaveInfo
{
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

	public string Content { get; set; }

	public string MsgId { get; set; }

	public bool OfflineMsg { get; set; }

	public int SenderUid { get; set; }

	public long UtcTime { get; set; }
}
