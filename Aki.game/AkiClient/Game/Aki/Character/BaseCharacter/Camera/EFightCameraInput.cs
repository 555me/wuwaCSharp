using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraInput.EFightCameraInput")]
public enum EFightCameraInput : byte
{
	None,
	滚轮轴影响臂长系数,
	镜头输入缓冲系数最小值,
	镜头输入缓冲系数最大值,
	镜头输入缓冲系数输入极值,
	镜头输入速率Min,
	镜头输入速率Max,
	镜头Yaw灵敏度系数最小值,
	镜头Yaw灵敏度系数最大值,
	镜头Yaw灵敏度系数输入极值,
	镜头Pitch灵敏度系数最小值,
	镜头Pitch灵敏度系数最大值,
	镜头Pitch灵敏度系数输入极值,
	倍化手柄输入倍率,
	辅助瞄准中心速度,
	辅助瞄准边缘速度,
	辅助瞄准最远距离,
	辅助瞄准阻尼系数,
	进入瞄准模式时长,
	进入瞄准模式速度初始值,
	进入瞄准模式速度结束值,
	镜头输入缓冲系数最小值_手柄_,
	镜头输入缓冲系数最大值_手柄_,
	镜头输入缓冲系数输入极值_手柄_,
	滚轮轴影响臂长系数_手柄,
	特定镜头Yaw灵敏度,
	特定镜头Pitch灵敏度,
	特定瞄准镜头Yaw灵敏度,
	特定瞄准镜头Pitch灵敏度,
	EFightCameraInput_MAX
}
