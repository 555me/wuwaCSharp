using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroRanchActionUnitType
{
	[OriginalName("Terrain")]
	Terrain,
	[OriginalName("Phantom")]
	Phantom,
	[OriginalName("Toy")]
	Toy,
	[OriginalName("Dungeon")]
	Dungeon,
	[OriginalName("Role")]
	Role
}
