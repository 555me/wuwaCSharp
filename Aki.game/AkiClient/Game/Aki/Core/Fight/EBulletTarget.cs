using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletTarget.EBulletTarget")]
public enum EBulletTarget : byte
{
	空,
	队伍角色,
	技能目标,
	攻击者锁定目标动态,
	攻击者锁定目标静态,
	自定义目标,
	子弹发射者,
	父子弹受击者,
	父子弹目标,
	前台角色锁定目标,
	外部传入坐标,
	技能目标前台,
	父子弹位置,
	EBulletTarget_MAX
}
