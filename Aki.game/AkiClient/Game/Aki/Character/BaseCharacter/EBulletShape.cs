using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBulletShape.EBulletShape")]
public enum EBulletShape : byte
{
	单位长方体,
	单位球体,
	扇形柱,
	圆柱,
	激光,
	自定义模型,
	大长方体,
	大球体,
	大扇形柱,
	大圆柱,
	EBulletShape_MAX
}
