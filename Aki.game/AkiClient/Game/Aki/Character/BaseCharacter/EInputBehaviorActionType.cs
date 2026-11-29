using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EInputBehaviorActionType.EInputBehaviorActionType")]
public enum EInputBehaviorActionType : byte
{
	播放蒙太奇,
	Tag增删,
	结束技能,
	EInputBehaviorActionType_MAX
}
