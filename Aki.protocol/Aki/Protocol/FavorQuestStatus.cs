using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FavorQuestStatus
{
	[OriginalName("Locked")]
	Locked,
	[OriginalName("CanAccept")]
	CanAccept,
	[OriginalName("Accepted")]
	Accepted,
	[OriginalName("Completed")]
	Completed
}
