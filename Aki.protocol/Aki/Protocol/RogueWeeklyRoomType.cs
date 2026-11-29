using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueWeeklyRoomType
{
	[OriginalName("Normal")]
	Normal,
	[OriginalName("Special")]
	Special,
	[OriginalName("Boss")]
	Boss
}
