using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletChildrenType.EBulletChildrenType")]
public enum EBulletChildrenType : byte
{
	无特殊触发,
	碰撞单位时触发,
	碰撞障碍物时触发,
	次数不足时销毁触发,
	时间销毁时触发,
	受击对象进入子弹范围触发,
	EBulletChildrenType_MAX
}
