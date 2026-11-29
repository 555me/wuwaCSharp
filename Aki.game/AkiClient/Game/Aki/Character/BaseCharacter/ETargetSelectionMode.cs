using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ETargetSelectionMode.ETargetSelectionMode")]
public enum ETargetSelectionMode : byte
{
	Disabled,
	EnemyOnly,
	GroundOnly,
	EnemyThenGround,
	ETargetSelectionMode_MAX
}
