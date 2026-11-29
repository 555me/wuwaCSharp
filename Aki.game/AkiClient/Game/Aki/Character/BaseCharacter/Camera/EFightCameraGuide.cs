using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraGuide.EFightCameraGuide")]
public enum EFightCameraGuide : byte
{
	None,
	修正角度Min,
	修正角度Max,
	额外臂长系数_目标水平距离_,
	额外臂长系数_目标高度差_,
	额外臂长限制,
	额外臂水平偏移系数_目标水平距离_,
	额外臂水平偏移上限,
	额外臂垂直偏移系数_目标高度差_,
	额外臂垂直偏移上限,
	InRangeMin,
	InRangeMax,
	OutRangeMin,
	OutRangeMax,
	CameraPitchMin,
	CameraPitchMax,
	CameraPitchOffset,
	NearerRange,
	EFightCameraGuide_MAX
}
