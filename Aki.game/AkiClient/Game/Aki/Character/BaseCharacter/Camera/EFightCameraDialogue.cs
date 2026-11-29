using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraDialogue.EFightCameraDialogue")]
public enum EFightCameraDialogue : byte
{
	None,
	淡入系数,
	淡入时间,
	淡出速率,
	检查旋转角度,
	检查最小俯仰角,
	检查最大俯仰角,
	调整旋转角度,
	调整最小俯仰角,
	调整最大俯仰角,
	中心点偏移比例,
	中心点最大偏移距离,
	对话镜头臂长,
	EFightCameraDialogue_MAX
}
