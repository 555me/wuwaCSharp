using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraClimb.EFightCameraClimb")]
public enum EFightCameraClimb : byte
{
	None,
	退出攀爬淡出时间,
	无操作等待时间,
	持续移动进入修正时间,
	镜头角度插值速度,
	角色移动基准速度,
	进入攀爬增加臂长,
	进入攀爬修正时间,
	进入攀爬淡出系数,
	攀爬基准臂长,
	臂长插值速度,
	镜头预期朝向与角色移动方向夹角,
	镜头预期朝向俯视角压缩倍率,
	镜头预期朝向仰视角压缩倍率,
	镜头预期朝向和角色面朝方向夹角合法范围,
	输入粘滞时间,
	登顶镜头插值速度,
	登顶镜头预期Pitch,
	大跨度输入角度阈值,
	大跨度输入角度延迟响应时间,
	停止输入延迟响应时间,
	EFightCameraClimb_MAX
}
