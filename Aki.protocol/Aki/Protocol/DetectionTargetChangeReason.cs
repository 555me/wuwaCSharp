using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DetectionTargetChangeReason
{
	[OriginalName("Kill")]
	Kill,
	[OriginalName("Visible")]
	Visible
}
