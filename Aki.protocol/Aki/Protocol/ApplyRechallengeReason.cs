using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ApplyRechallengeReason
{
	[OriginalName("Settle")]
	Settle,
	[OriginalName("Dead")]
	Dead
}
