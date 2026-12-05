using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActivityOpenType
{
	[OriginalName("TimeLimited")]
	TimeLimited,
	[OriginalName("Permanent")]
	Permanent,
	[OriginalName("LimitToPermanent")]
	LimitToPermanent
}
