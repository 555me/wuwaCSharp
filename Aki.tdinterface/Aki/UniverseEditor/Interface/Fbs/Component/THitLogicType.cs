namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum THitLogicType : byte
{
	NONE,
	IHitLogicActionByHitType,
	IHitLogicChangeByPartHit,
	IHitLogicChangeCountDownState,
	IHitLogicChangeLockState,
	IHitLogicChangeNextAndLockTargetState,
	IHitLogicChangeNextState,
	IHitLogicChangeTargetState
}
