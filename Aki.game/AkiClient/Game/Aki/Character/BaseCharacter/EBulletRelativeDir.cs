using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBulletRelativeDir.EBulletRelativeDir")]
public enum EBulletRelativeDir : byte
{
	发射者,
	子弹中心,
	子弹方向,
	无影响,
	子弹中心相对位置,
	EBulletRelativeDir_MAX
}
