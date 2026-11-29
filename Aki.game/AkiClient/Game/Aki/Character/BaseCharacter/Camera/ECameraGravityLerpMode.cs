using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/ECameraGravityLerpMode.ECameraGravityLerpMode")]
public enum ECameraGravityLerpMode : byte
{
	None,
	Time,
	AngleVelocity,
	ECameraGravityLerpMode_MAX
}
