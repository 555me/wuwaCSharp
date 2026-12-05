using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFreeCameraLimit.EFreeCameraLimit")]
public enum EFreeCameraLimit : byte
{
	None,
	世界X轴偏移上界,
	世界X轴偏移下界,
	世界Y轴偏移上界,
	世界Y轴偏移下界,
	世界Z轴偏移上界,
	世界Z轴偏移下界,
	最小FOV,
	最大FOV,
	Yaw限制Min,
	Yaw限制Max,
	Pitch限制Min,
	Pitch限制Max,
	EFreeCameraLimit_MAX
}
