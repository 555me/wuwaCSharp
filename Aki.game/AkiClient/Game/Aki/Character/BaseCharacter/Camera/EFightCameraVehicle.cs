using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraVehicle.EFightCameraVehicle")]
public enum EFightCameraVehicle : byte
{
	None,
	相机目标以载具为中心,
	相机挂载到载具上,
	EFightCameraVehicle_MAX
}
