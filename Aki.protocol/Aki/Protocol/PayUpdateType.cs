using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PayUpdateType
{
	[OriginalName("None")]
	None,
	[OriginalName("Daily")]
	Daily,
	[OriginalName("Weekly")]
	Weekly,
	[OriginalName("Monthly")]
	Monthly,
	[OriginalName("Forever")]
	Forever
}
