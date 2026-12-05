using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraModify.EFightCameraModify")]
public enum EFightCameraModify : byte
{
	None,
	臂长还原过渡速度,
	臂偏移还原过渡速度,
	旋转还原过渡速度,
	Fov还原过渡速度,
	臂偏移原点还原过渡速度,
	EFightCameraModify_MAX
}
