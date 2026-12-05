using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoguelikeRoomType
{
	[OriginalName("Normal")]
	Normal,
	[OriginalName("Special")]
	Special,
	[OriginalName("Boss")]
	Boss
}
