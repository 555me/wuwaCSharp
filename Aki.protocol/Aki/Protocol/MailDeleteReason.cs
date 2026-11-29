using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MailDeleteReason
{
	[OriginalName("OverTime")]
	OverTime,
	[OriginalName("OverSize")]
	OverSize,
	[OriginalName("OfflineEvent")]
	OfflineEvent,
	[OriginalName("PublicCancelled")]
	PublicCancelled,
	[OriginalName("PlayerDelete")]
	PlayerDelete
}
