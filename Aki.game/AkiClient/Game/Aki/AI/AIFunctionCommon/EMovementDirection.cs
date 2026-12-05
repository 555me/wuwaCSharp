using UnrealEngine.Service;

namespace AkiClient.Game.Aki.AI.AIFunctionCommon;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/AI/AIFunctionCommon/EMovementDirection.EMovementDirection")]
public enum EMovementDirection : byte
{
	前,
	后,
	左,
	右,
	停,
	EMovementDirection_MAX
}
