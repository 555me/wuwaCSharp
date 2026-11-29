using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EMatchAcceptInviteResult
{
	[OriginalName("Accept")]
	Accept,
	[OriginalName("ActiveRefuse")]
	ActiveRefuse,
	[OriginalName("TimeOutRefuse")]
	TimeOutRefuse
}
