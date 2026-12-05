using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletDestOffset.EBulletDestOffset")]
public enum EBulletDestOffset : byte
{
	发射者朝向,
	目标朝向,
	发射者向目标点,
	EBulletDestOffset_MAX
}
