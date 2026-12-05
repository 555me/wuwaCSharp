using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MapOpenType
{
	[OriginalName("HotKey")]
	HotKey,
	[OriginalName("Mouse")]
	Mouse,
	[OriginalName("Other")]
	Other
}
