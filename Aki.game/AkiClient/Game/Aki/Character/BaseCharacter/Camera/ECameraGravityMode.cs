using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/ECameraGravityMode.ECameraGravityMode")]
public enum ECameraGravityMode : byte
{
	None,
	FixedGravityDirect,
	CameraTargetGravityDirect,
	ECameraGravityMode_MAX
}
