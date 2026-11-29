using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECustomCameraMode.ECustomCameraMode")]
public enum ECustomCameraMode : byte
{
	LockOn,
	Sequence,
	Widget,
	Scene,
	Orbital,
	Free,
	ECustomCameraMode_MAX
}
