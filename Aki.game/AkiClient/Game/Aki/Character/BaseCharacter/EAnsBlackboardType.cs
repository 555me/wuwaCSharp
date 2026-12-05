using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EAnsBlackboardType.EAnsBlackboardType")]
public enum EAnsBlackboardType : byte
{
	Direct,
	Location,
	EntityId,
	Int,
	EAnsBlackboardType_MAX
}
