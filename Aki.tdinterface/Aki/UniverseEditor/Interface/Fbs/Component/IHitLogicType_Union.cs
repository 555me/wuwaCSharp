namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum IHitLogicType_Union : byte
{
	NONE,
	IHitLogicType,
	IHitLogicChangeNextState,
	IHitLogicChangeLockState,
	IHitLogicChangeCountDownState,
	IHitLogicChangeNextAndLockTargetState,
	IHitLogicChangeTargetState,
	IHitLogicChangeByPartHit,
	IHitLogicActionByHitType
}
