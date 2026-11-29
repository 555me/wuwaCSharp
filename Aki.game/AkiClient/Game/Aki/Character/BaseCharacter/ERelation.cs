using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ERelation.ERelation")]
public enum ERelation : byte
{
	None,
	Friend,
	Enemy,
	ERelation_MAX
}
