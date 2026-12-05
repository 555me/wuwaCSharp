using UnrealEngine.Service;

namespace AkiClient.Game.Aki.TypeScript.Game.NewWorld.Bullet.LogicDataClass;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/EBulletLogicStage.EBulletLogicStage")]
public enum EBulletLogicStage : byte
{
	OnBegin,
	OnHit,
	OnDestroy,
	OnRebound,
	OnSupport,
	ReplaceMove,
	OnHitBullet,
	OnBulletCollision,
	EBulletLogicStage_MAX
}
