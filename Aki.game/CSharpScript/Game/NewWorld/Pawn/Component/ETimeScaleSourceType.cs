namespace CSharpScript.Game.NewWorld.Pawn.Component;

public enum ETimeScaleSourceType
{
	DefaultTimeScale = 0,
	MyBullet = 1,
	OthersBullet = 2,
	Counter = 3,
	BeCountered = 4,
	BattleSettlement = 5,
	Buff = 6,
	PanelQte = 7,
	TimeStopMachine = 8,
	InnerPauseLock = 9,
	InnerNormalizeTimeScaleLock = 10,
	InnerDelayLock = InnerNormalizeTimeScaleLock,
	InnerForceTimeScale = 11,
	Portal = 12,
	DeathEffect = 13,
	PhantomArenaBattle = 14,
	SelfCentered = 15,
	SelfBeHit = 16,
	DeadEyeMode = 17,
	ElementalField = 18,
	WithKscEntityUpdate = 19,
	MAX = 20,
	UiModel = 21
}
