using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Component;

[EnumExtensions]
public enum EHitLogicType
{
	ChangeNextState,
	ChangeCountDownState,
	ChangeLockState,
	ChangeNextAndLockTargetState,
	ChangeTargetState,
	ChangeByPartHit,
	ActionByHitType
}
