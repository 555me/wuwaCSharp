using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraAuto.EFightCameraAuto")]
public enum EFightCameraAuto : byte
{
	None,
	目标比角色更靠近镜头时额外臂长,
	额外臂长最小增量_目标距离_,
	额外臂长最大增量_目标距离_,
	额外臂长最大距离_目标距离_,
	额外臂长最小增量_目标高度_,
	角色屏幕高度参考,
	额外臂垂直偏移系数_角色屏幕高度与参考值差_,
	额外臂长最大增量_目标高度_,
	额外臂长最大距离_目标高度_,
	额外臂水平偏移最小偏移_目标距离_,
	臂长过渡速度,
	臂偏移过渡速度,
	检测屏幕内MinX_外_,
	检测屏幕内MaxX_外_,
	检测屏幕内MinY_外_,
	检测屏幕内MaxY_外_,
	额外臂水平偏移最大偏移_目标距离_,
	额外臂水平偏移最大距离_目标距离_,
	额外臂垂直偏移最小偏移_目标高度差_,
	额外臂垂直偏移最大偏移_目标高度差_,
	额外臂垂直偏移与目标最大高度差_目标高度差_,
	额外臂垂直偏移速度,
	额外臂垂直偏移与目标最小高度差_目标高度差_,
	EFightCameraAuto_MAX
}
