using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum WorldTeamPlayerChangeType
{
	[OriginalName("Name")]
	Name,
	[OriginalName("Head")]
	Head,
	[OriginalName("Level")]
	Level,
	[OriginalName("Signature")]
	Signature,
	[OriginalName("PlayerTitle")]
	PlayerTitle,
	[OriginalName("Sex")]
	Sex
}
