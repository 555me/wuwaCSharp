using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraGravity.EFightCameraGravity")]
public enum EFightCameraGravity : byte
{
	None,
	开启过渡到指定重力方向,
	过渡角速度,
	EFightCameraGravity_MAX
}
