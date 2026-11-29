using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletObject.EBulletObject")]
public enum EBulletObject : byte
{
	空,
	攻击者,
	受击者,
	执行GB的子弹,
	EBulletObject_MAX
}
