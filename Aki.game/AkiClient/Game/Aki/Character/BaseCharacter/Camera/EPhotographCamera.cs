using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EPhotographCamera.EPhotographCamera")]
public enum EPhotographCamera : byte
{
	None,
	战斗拍照角色最大虚化仰视角,
	战斗拍照角色开始虚化距离,
	战斗拍照角色最大虚化距离,
	战斗拍照角色虚化不透明度,
	拍照界面npc开始虚化距离,
	拍照界面npc最大虚化距离,
	拍照界面npc虚化不透明度,
	角色开始虚化距离,
	角色最大虚化距离,
	角色开始虚化仰视角,
	角色最大虚化仰视角,
	角色虚化不透明度,
	角色开始虚化屏幕占比,
	角色最大虚化屏幕占比,
	战斗拍照角色开始虚化仰视角,
	EPhotographCamera_MAX
}
