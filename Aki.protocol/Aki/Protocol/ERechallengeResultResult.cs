using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ERechallengeResultResult
{
	[OriginalName("Accept")]
	Accept,
	[OriginalName("ActiveRefuse")]
	ActiveRefuse,
	[OriginalName("TimeOutRefuse")]
	TimeOutRefuse
}
