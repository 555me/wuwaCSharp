using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GravityFlipType
{
	[OriginalName("GravityUp")]
	GravityUp,
	[OriginalName("GravityDown")]
	GravityDown,
	[OriginalName("GravityLeft")]
	GravityLeft,
	[OriginalName("GravityRight")]
	GravityRight
}
