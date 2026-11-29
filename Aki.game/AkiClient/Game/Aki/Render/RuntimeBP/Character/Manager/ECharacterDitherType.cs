using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Manager/ECharacterDitherType.ECharacterDitherType")]
public enum ECharacterDitherType : byte
{
	UnDefined,
	Fight,
	Sequence,
	Temporary,
	CanBePassedThrough,
	ECharacterDitherType_MAX
}
