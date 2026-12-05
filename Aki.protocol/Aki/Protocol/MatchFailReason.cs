using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MatchFailReason
{
	[OriginalName("TimeOut")]
	TimeOut,
	[OriginalName("NotAccept")]
	NotAccept,
	[OriginalName("ServerError")]
	ServerError
}
