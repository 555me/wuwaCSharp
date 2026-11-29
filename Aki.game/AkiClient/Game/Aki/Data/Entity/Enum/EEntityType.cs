using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Entity.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Entity/Enum/EEntityType.EEntityType")]
public enum EEntityType : byte
{
	Player,
	Npc,
	Monster,
	Spawner,
	Building,
	Gather,
	Treasure,
	Vision,
	Animal,
	ClientOnly,
	Vehicle,
	PlayerEntity,
	SceneEntity,
	EEntityType_MAX
}
