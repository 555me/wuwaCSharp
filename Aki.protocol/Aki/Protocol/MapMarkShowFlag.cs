using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MapMarkShowFlag
{
	[OriginalName("Hide")]
	Hide,
	[OriginalName("ShowNormal")]
	ShowNormal,
	[OriginalName("ShowDisable")]
	ShowDisable
}
