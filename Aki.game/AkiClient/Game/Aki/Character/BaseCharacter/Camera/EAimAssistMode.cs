using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EAimAssistMode.EAimAssistMode")]
public enum EAimAssistMode : byte
{
	Closed,
	OpenOnStart,
	FullyOpen,
	EAimAssistMode_MAX
}
