using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Entity.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Entity/Enum/EDetachType.EDetachType")]
public enum EDetachType : byte
{
	ManualDestroy,
	EntityDestroy,
	DestroyExternal,
	EDetachType_MAX
}
