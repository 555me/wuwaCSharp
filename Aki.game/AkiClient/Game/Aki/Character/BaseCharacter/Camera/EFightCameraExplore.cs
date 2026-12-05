using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraExplore.EFightCameraExplore")]
public enum EFightCameraExplore : byte
{
	None,
	修正角度Min,
	修正角度Max,
	InRangeMin,
	InRangeMax,
	OutRangeMin,
	OutRangeMax,
	摄像机合法角度_移动方向_,
	移动方向合法角度_看向点方向_,
	EFightCameraExplore_MAX
}
