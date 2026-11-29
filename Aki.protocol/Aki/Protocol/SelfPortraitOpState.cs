using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SelfPortraitOpState
{
	[OriginalName("SelfPortraitEnter")]
	SelfPortraitEnter,
	[OriginalName("SelfPortraitExit")]
	SelfPortraitExit
}
