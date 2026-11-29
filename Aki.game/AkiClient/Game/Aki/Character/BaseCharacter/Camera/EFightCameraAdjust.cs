using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraAdjust.EFightCameraAdjust")]
public enum EFightCameraAdjust : byte
{
	None,
	摄像机最小Pitch_目标比角色矮_,
	摄像机最大Pitch_目标比角色矮_,
	摄像机最小Pitch_目标比角色高_,
	摄像机最大Pitch_目标比角色高_,
	近距离范围,
	近距离修正最小角度,
	近距离修正最大角度,
	远距离修正最小角度,
	远距离修正最大角度,
	检测屏幕内MinX,
	检测屏幕内MaxX,
	检测屏幕内MinY,
	检测屏幕内MaxY,
	技能修正过渡时间,
	EFightCameraAdjust_MAX
}
