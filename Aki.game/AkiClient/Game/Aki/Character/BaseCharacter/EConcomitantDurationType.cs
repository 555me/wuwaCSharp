using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EConcomitantDurationType.EConcomitantDurationType")]
public enum EConcomitantDurationType : byte
{
	永久持续,
	蒙太奇结束消失,
	固定时间,
	帧事件结束时消失,
	EConcomitantDurationType_MAX
}
