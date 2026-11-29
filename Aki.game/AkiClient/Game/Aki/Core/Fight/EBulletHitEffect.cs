using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletHitEffect.EBulletHitEffect")]
public enum EBulletHitEffect : byte
{
	时间销毁触发,
	子弹打断销毁触发,
	碰撞障碍物触发,
	碰撞水体触发,
	碰撞单位触发,
	碰撞障碍物销毁触发,
	碰撞单位销毁触发,
	触发弱点打击特效,
	次数不足时触发,
	碰撞无敌单位触发,
	触发极限闪避,
	命中处插箭,
	特殊命中特效,
	EBulletHitEffect_MAX
}
