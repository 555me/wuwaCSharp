using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DetectionType
{
	[OriginalName("NormalMonster")]
	NormalMonster,
	[OriginalName("Dungeon")]
	Dungeon,
	[OriginalName("SilentArea")]
	SilentArea,
	[OriginalName("Material")]
	Material
}
