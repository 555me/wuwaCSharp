using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EInitialVelocityDirection.EInitialVelocityDirection")]
public enum EInitialVelocityDirection : byte
{
	默认,
	面向目标,
	面向发射者,
	父子弹方向,
	跟随骨骼默认朝向,
	面向发射者锁定目标,
	面向自定义目标,
	队伍角色,
	父子弹受击者,
	父子弹目标,
	前台角色锁定目标,
	伴生物,
	伴生物朝向,
	世界旋转,
	跟随技能目标旋转,
	面向父子弹位置,
	EInitialVelocityDirection_MAX
}
