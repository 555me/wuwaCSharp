using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EntityConfigType
{
	[OriginalName("OldEntity")]
	OldEntity,
	[OriginalName("Level")]
	Level,
	[OriginalName("Global")]
	Global,
	[OriginalName("Character")]
	Character,
	[OriginalName("Template")]
	Template,
	[OriginalName("Prefab")]
	Prefab
}
