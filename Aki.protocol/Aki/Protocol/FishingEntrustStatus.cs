using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FishingEntrustStatus
{
	[OriginalName("Created")]
	Created,
	[OriginalName("Acceptable")]
	Acceptable,
	[OriginalName("Accepted")]
	Accepted
}
