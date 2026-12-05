using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraSocketOverrideType.EFightCameraSocketOverrideType")]
public enum EFightCameraSocketOverrideType : byte
{
	骨骼有效才覆盖,
	骨骼无条件覆盖,
	EFightCameraSocketOverrideType_MAX
}
