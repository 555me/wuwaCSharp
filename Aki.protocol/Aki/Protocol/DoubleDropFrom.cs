using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DoubleDropFrom
{
	[OriginalName("UnDefineDouble")]
	UnDefineDouble,
	[OriginalName("DoubleActivity")]
	DoubleActivity,
	[OriginalName("FromRegress")]
	FromRegress
}
