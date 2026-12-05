using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EInputBehaviorInputAction.EInputBehaviorInputAction")]
public enum EInputBehaviorInputAction : byte
{
	攻击,
	技能1,
	大招,
	幻象1,
	幻象2,
	闪避,
	跳跃,
	锁定目标,
	瞄准,
	下降,
	EInputBehaviorInputAction_MAX
}
