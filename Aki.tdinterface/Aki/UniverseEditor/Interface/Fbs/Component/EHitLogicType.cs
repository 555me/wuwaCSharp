namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum EHitLogicType : byte
{
	ChangeNextState,
	ChangeCountDownState,
	ChangeLockState,
	ChangeNextAndLockTargetState,
	ChangeTargetState,
	ChangeByPartHit,
	ActionByHitType
}
