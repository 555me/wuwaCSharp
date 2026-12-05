using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraType.EFightCameraType")]
public enum EFightCameraType : byte
{
	基础镜头,
	战斗镜头,
	子镜头,
	锁定目标镜头,
	伴随目标镜头,
	EFightCameraType_MAX
}
