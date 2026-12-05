using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletEffectParam.EBulletEffectParam")]
public enum EBulletEffectParam : byte
{
	无,
	激光子弹特效原长度,
	相对位置,
	相对旋转,
	缩放,
	特效质量,
	移动端子弹特效DA,
	EBulletEffectParam_MAX
}
