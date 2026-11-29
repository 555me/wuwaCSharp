using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraSidestep.EFightCameraSidestep")]
public enum EFightCameraSidestep : byte
{
	None,
	旋转角速度插值速率,
	俯仰角插值速率,
	相机俯角偏移,
	最大俯角,
	最大仰角,
	俯仰修正时间阈值,
	俯仰角加速度,
	自动偏转最大角速度,
	移动输入恢复臂长目标值下限,
	移动输入恢复臂长目标值上限,
	移动输入恢复臂长最小速度,
	移动输入恢复臂长最大速度,
	移动输入恢复臂长与目标臂长最大差值,
	EFightCameraSidestep_MAX
}
