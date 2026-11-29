using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EEntityType
{
	[OriginalName("Player")]
	Player = 0,
	[OriginalName("Npc")]
	Npc = 1,
	[OriginalName("Monster")]
	Monster = 2,
	[OriginalName("SceneItem")]
	SceneItem = 5,
	[OriginalName("Custom")]
	Custom = 6,
	[OriginalName("Vision")]
	Vision = 7,
	[OriginalName("Animal")]
	Animal = 8,
	[OriginalName("ClientOnly")]
	ClientOnly = 9,
	[OriginalName("Vehicle")]
	Vehicle = 10,
	[OriginalName("PlayerEntity")]
	PlayerEntity = 11,
	[OriginalName("SceneEntity")]
	SceneEntity = 12
}
