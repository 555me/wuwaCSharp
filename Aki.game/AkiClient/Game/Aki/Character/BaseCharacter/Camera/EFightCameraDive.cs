using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraDive.EFightCameraDive")]
public enum EFightCameraDive : byte
{
	None,
	潜水修正目标仰角,
	潜水修正目标俯角,
	潜水角度修正速度,
	触发修正的输入时间,
	EFightCameraDive_MAX
}
