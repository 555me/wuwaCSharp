using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EPositionStandard.EPositionStandard")]
public enum EPositionStandard : byte
{
	发射者位置,
	技能目标位置,
	世界位置,
	父子弹或外部位置,
	攻击者锁定目标位置,
	自定义目标,
	队伍角色,
	父子弹受击者,
	父子弹目标,
	前台角色锁定目标,
	伴生物,
	伴生物位置和朝向,
	技能目标位置和朝向,
	EPositionStandard_MAX
}
